using System;
using System.Collections.Generic;
using System.Text;

namespace Raynegard_Asset_Extractor
{
    public class RG_Main
    {
        public static void SortOut_BIN_SSF(string[] Unsorted_Data_Files, out List<string> RG_BIN_Files, out List<string> RG_SSF_Files)
        {
            RG_BIN_Files = new List<string>();
            RG_SSF_Files = new List<string>();
            foreach (string RG_File in Unsorted_Data_Files)
            {
                if (Path.GetExtension(RG_File).Equals(".bin")) RG_BIN_Files.Add(RG_File);
                if (Path.GetExtension(RG_File).Equals(".ssf")) RG_SSF_Files.Add(RG_File);
            }
        }
        public static void Convert_SSF_Files(List<string> RG_SSF_Files, string Output_Directory)
        {
            int i = 1;
            foreach (string RG_SSF in RG_SSF_Files)
            {
                RG_ProgressTracker.ProgressUpdate(i++, RG_SSF_Files.Count, ".SSF sound files to .WAV");
                byte[] raw_bytes = File.ReadAllBytes(RG_SSF);
                string ssf_filepath = Output_Directory + "\\SSF\\" + Path.GetFileNameWithoutExtension(RG_SSF) + ".wav";

                RG_SSF_Converter.Convert_SSF_to_WAV_and_save(raw_bytes, ssf_filepath, true);
            }
        }
        public static List<string> SortOut_BIN_HeaderFiles(List<string> RG_BIN_Files)
        {
            List<string> RG_BIN_Header_Files = new List<string>();
            foreach (string RG_BIN in RG_BIN_Files)
            {
                string filename = Path.GetFileNameWithoutExtension(RG_BIN);
                int filename_length = filename.Length;
                if (filename[filename_length - 1] == 'h')
                {
                    RG_BIN_Header_Files.Add(RG_BIN);
                }
            }
            return RG_BIN_Header_Files;
        }
        public static void ProcessBinFiles(FileDump file_dump)
        {
            Console.WriteLine("Processing SEDATA sound data");
            RG_Process_File.Process_SoundBIN(file_dump.Sedata);
            Console.WriteLine("Processing Bitmap image data");
            RG_Process_File.Process_ImageBIN(file_dump.Bitmap);
            Console.WriteLine("Processing Cockpit image data");
            RG_Process_File.Process_ImageBIN(file_dump.Cockpit);
            Console.WriteLine("Processing EtcImage image data");
            RG_Process_File.Process_ImageBIN(file_dump.EtcImage);
            Console.WriteLine("Processing Sprite image data");
            RG_Process_File.Process_ImageBIN(file_dump.Sprite);
            Console.WriteLine("Processing Texture image data");
            RG_Process_File.Process_ImageBIN(file_dump.Texture);



            Console.WriteLine("Processing NPCdata text data");
            RG_Process_File.Process_BIN(file_dump.Npcdata);
            Console.WriteLine("Processing Textdata text data");
            RG_Process_File.Process_BIN(file_dump.Textdata);
            Console.WriteLine("Processing Point text data");
            RG_Process_File.Process_BIN(file_dump.Point);
            Console.WriteLine("Processing Seqence text data");
            RG_Process_File.Process_BIN(file_dump.Seqence);
            Console.WriteLine("Processing Palette text data");
            RG_Process_File.Process_BIN(file_dump.Palette);
            Console.WriteLine("Processing Mapdata text data");
            RG_Process_File.Process_BIN(file_dump.Mapdata);

            Console.WriteLine("Processing Entity Pattern Sprites");
            RG_Process_File.Process_PatternBIN(file_dump.Pattern, file_dump.Palette);

            Console.WriteLine("Processing Mapdata Models");
            RG_Process_File.Process_ModelBIN(file_dump.Mapdata, file_dump.Texture, file_dump.Sprite);
        }
        public static FileDump Extract_BIN(List<string> RG_BIN_Header_Files, string Output_Directory)
        {
            FileDump file_dump = new FileDump();
            int i = 1;
            foreach (string RG_BIN_header in RG_BIN_Header_Files)
            {
                RG_ProgressTracker.ProgressUpdate(i++, RG_BIN_Header_Files.Count, "ExtractBIN");
                byte[] HeaderFile_Bytes = File.ReadAllBytes(RG_BIN_header);
                string RG_Header_directory_name = Path.GetDirectoryName(RG_BIN_header);
                string RG_BIN_base_path = RG_Header_directory_name;
                string RG_BIN_header_name = Path.GetFileNameWithoutExtension(RG_BIN_header);
                RG_BIN_base_path += "\\" + Path.GetFileNameWithoutExtension(RG_BIN_header);
                RG_BIN_base_path = RG_BIN_base_path.Substring(0, RG_BIN_base_path.Length - 1); //remove the "h" to get the base file
                RG_BIN_base_path += ".bin";
                byte[] BaseFile_Bytes = File.ReadAllBytes(RG_BIN_base_path);

                RG_BIN_Extractor.RG_Header_Data header_data = RG_BIN_Extractor.BIN_Header_Get_File_Info(HeaderFile_Bytes);
                List<RG_BIN_Extractor.RG_FileData> basefiles = new List<RG_BIN_Extractor.RG_FileData>();


                string new_file_output_directory = Output_Directory + "\\BIN\\" + Path.GetFileNameWithoutExtension(RG_BIN_base_path);
                Directory.CreateDirectory(new_file_output_directory);

                int RG_Switch_Int = RG_SwitchLogic.BinHeaderSwitch(RG_BIN_header_name);
                bool BIN_IsEncrypted = RG_SwitchLogic.IsEncrypted(RG_Switch_Int);
                bool BIN_HasDirectory = RG_SwitchLogic.HasDirectory(RG_Switch_Int);

                basefiles = RG_BIN_Extractor.BIN_BaseFile_Get_Files(BaseFile_Bytes, header_data, BIN_HasDirectory, BIN_IsEncrypted);

                RG_SwitchLogic.FileDump_Enter(RG_Switch_Int, ref file_dump, basefiles, new_file_output_directory);
            }
            return file_dump;
        }
        public static void Extract_CockpitDefine(string RG_Data, string Output_Directory)
        {

            string cockpitdefine_name = "cockpitdefine";
            string file_path = RG_Data + "\\" + cockpitdefine_name + ".bin";
            string output_path = Output_Directory + "\\" + cockpitdefine_name + ".txt";

            RG_cockpit_define.Write_cockpit_define2(file_path, output_path);
        }
    }
}
