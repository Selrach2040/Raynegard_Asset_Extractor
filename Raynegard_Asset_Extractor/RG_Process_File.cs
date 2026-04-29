using Raynegard_Asset_Extractor;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using static Raynegard_Asset_Extractor.RG_BIN_Extractor;

namespace Raynegard_Asset_Extractor
{
    public class RG_Process_File
    {
        public static void Process_ImageBIN(FileCollection file_data)
        {
            int i = 1;
            foreach (RG_BIN_Extractor.RG_FileData new_file in file_data.Files)
            {
                RG_ProgressTracker.ProgressUpdate(i++, file_data.Files.Count, "ImageData");
                /*
                bool Do_Skip = (new_file.file_name.Equals("632") && RG_Switch_Int == 0);
                Do_Skip = Do_Skip || (new_file.file_name.Equals("114") && RG_Switch_Int == 1);
                Do_Skip = Do_Skip || ((new_file.file_name.Equals("7") || new_file.file_name.Equals("47")) && RG_Switch_Int == 2);
                Do_Skip = Do_Skip || ((new_file.file_name.Equals("72") && RG_Switch_Int == 10));
                Do_Skip = Do_Skip || ((new_file.file_name.Equals("2812") && RG_Switch_Int == 12));
                if (Do_Skip) continue;
                */
                int P_size = BitConverter.ToUInt16(new_file.file_data, 0);
                int X_size = BitConverter.ToUInt16(new_file.file_data, 2);
                int Y_size = BitConverter.ToUInt16(new_file.file_data, 4);
                int Expected_File_size = 8;
                Expected_File_size += P_size * 3;
                Expected_File_size += X_size * Y_size;
                if (new_file.file_data.Length != Expected_File_size) continue;

                int[] raw_pixels = RG_IMG_Converter.Extract_Pixels(new_file.file_data, X_size, Y_size);
                Bitmap new_bitmap = RG_IMG_Converter.Make_Image(X_size, Y_size, raw_pixels);
                string new_file_path = file_data.Directory + "\\IMG\\" + new_file.file_name + ".png";
                Directory.CreateDirectory(Path.GetDirectoryName(new_file_path));
                new_bitmap.Save(new_file_path, ImageFormat.Png);
            }
        }
        public static void Process_PatternBIN(FileCollection file_data, FileCollection palette_data)
        {
            for (int i = 0; i < file_data.Files.Count; i++)
            {
                RG_ProgressTracker.ProgressUpdate(i + 1, file_data.Files.Count, "Pattern data");
                RG_BIN_Extractor.RG_FileData new_file = file_data.Files[i];

                List<RG_FileData> packaged_file_list = new List<RG_FileData>();
                int number_of_sprites = BitConverter.ToInt32(new_file.file_data, 0);
                if (number_of_sprites * 8 > file_data.Files[i].file_data.Length) continue;
                if (number_of_sprites > file_data.Files[i].file_data.Length) continue;
                if (number_of_sprites < 1) continue;
                for (int j = 0; j < number_of_sprites; j++)
                {
                    if ((10 + (j * 8)) + 1 > new_file.file_data.Length) continue;
                    int offset = BitConverter.ToInt32(new_file.file_data, 4 + (j * 8));
                    int x_size = BitConverter.ToInt16(new_file.file_data, 8 + (j * 8));
                    int y_size = BitConverter.ToInt16(new_file.file_data, 10 + (j * 8));
                    int pixelcount = x_size * y_size;
                    byte[] packaged_bytes = new byte[pixelcount];
                    int FileEndPosition = offset + (x_size * y_size);

                    if (pixelcount < 1 || (FileEndPosition > new_file.file_data.Length))
                    {
                        Console.Error.WriteLine("Invalid Imagesize file:" + new_file.file_name + " I:" + j);
                        continue;
                    }
                    int[] sprite_sheet_palette = Get_Palette(palette_data.Files[i].file_data);
                    Array.Copy(new_file.file_data, offset, packaged_bytes, 0, packaged_bytes.Length);
                    int[] raw_pixels = RG_IMG_Converter.Extract_Pixels(packaged_bytes, x_size, y_size, sprite_sheet_palette);
                    Bitmap new_bitmap = RG_IMG_Converter.Make_Imagev2(x_size, y_size, raw_pixels);
                    string new_file_path = file_data.Directory + "\\IMG\\" + new_file.file_name + "\\" + j + ".png";
                    Directory.CreateDirectory(Path.GetDirectoryName(new_file_path));
                    new_bitmap.Save(new_file_path, ImageFormat.Png);
                }
            }
        }
        private static int[] Get_Palette(byte[] palette_data)
        {
            int entries = palette_data.Length / 4;
            int[] short_palette = new int[entries];
            for (int i = 0; i < entries; i++)
            {
                int color_int = BitConverter.ToInt32(palette_data, i * 4);
                //color_int = (short)color_int;

                short_palette[i] = I32To16(color_int);// (r5 << 11) | (g5 << 5) | b5;
            }
            return short_palette;
        }
        public static UInt16 I32To16(Int32 color)
        {
            int a = (color >> 24) & 0xFF;
            int r = (color >> 16) & 0xFF;
            int g = (color >> 8) & 0xFF;
            int b = (color & 0xFF);

            int a1 = (a > 0) ? 0x8000 : 0x0000;
            int r5 = (r >> 3) & 0x1F;
            int g5 = (g >> 3) & 0x1F;
            int b5 = (b >> 3) & 0x1F;

            return (UInt16)(a1 | (r5 << 10) | (g5 << 5) | b5);
            //return (UInt16)(a1 | b5 | (g5 << 5) | (r5 << 10));
        }
        public static void Process_SoundBIN(FileCollection file_data)
        {
            int i = 1;
            foreach (RG_BIN_Extractor.RG_FileData new_file in file_data.Files)
            {
                RG_ProgressTracker.ProgressUpdate(i++, file_data.Files.Count, "SoundData");

                string new_file_path = file_data.Directory + "\\SSF\\" + new_file.file_name + ".wav";
                Directory.CreateDirectory(Path.GetDirectoryName(new_file_path));

                RG_SSF_Converter.Convert_SSF_to_WAV_and_save(new_file.file_data, new_file_path,false);
            }
        }
        public static void Process_ModelBIN(FileCollection file_data, FileCollection texture_data, FileCollection sprite_data)
        {
            List<RG_OBJ_Converter.KND_ImageData> texturedata = RG_OBJ_Converter.ExtractImageDimensions(texture_data.Files);
            List<RG_OBJ_Converter.KND_ImageData> spritedata = RG_OBJ_Converter.ExtractImageDimensions(sprite_data.Files);
            int i = 1;
            foreach (RG_BIN_Extractor.RG_FileData new_file in file_data.Files)
            {
                RG_ProgressTracker.ProgressUpdate(i++, file_data.Files.Count, "Model data");
                List<string> knd_lines = new List<string>();
                if (!(Path.GetExtension(new_file.file_name).Equals(".knd") || Path.GetExtension(new_file.file_name).Equals(".knd_p"))) continue;
                using (var ms = new MemoryStream(new_file.file_data))
                using (var reader = new StreamReader(ms, Encoding.ASCII))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        // Process each line here
                        knd_lines.Add(line);
                    }
                }
                string knd_name = Path.GetFileNameWithoutExtension(new_file.file_name);

                RG_OBJ_Converter.KND_Struct knd_data = RG_OBJ_Converter.ProcessData(knd_lines, texturedata, spritedata);
                string obj_string = RG_OBJ_Converter.Convert_To_OBJ(knd_data, knd_name);
                string mtl_string = RG_OBJ_Converter.Convert_To_MTL(knd_data, knd_name);
                if (obj_string == null || mtl_string == null) continue;

                string out_filename_only = Path.GetFileNameWithoutExtension(new_file.file_name);
                string obj_out_path = file_data.Directory + "\\MDL\\" + out_filename_only + ".obj";
                string mtl_out_path = file_data.Directory + "\\MDL\\" + out_filename_only + ".mtl";
                Directory.CreateDirectory(Path.GetDirectoryName(obj_out_path));
                File.WriteAllText(obj_out_path, obj_string);
                File.WriteAllText(mtl_out_path, mtl_string);
            }
        }
        public static void Process_BIN(FileCollection file_data)
        {
            int i = 1;
            foreach (RG_BIN_Extractor.RG_FileData new_file in file_data.Files)
            {
                RG_ProgressTracker.ProgressUpdate(i++, file_data.Files.Count, "Text data");
                string new_file_path = file_data.Directory + "\\" + new_file.file_name;
                Directory.CreateDirectory(Path.GetDirectoryName(new_file_path));
                File.WriteAllBytes(new_file_path, new_file.file_data);
            }
        }
    }
}
