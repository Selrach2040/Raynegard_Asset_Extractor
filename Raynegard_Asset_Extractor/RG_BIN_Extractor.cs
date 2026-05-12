using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Raynegard_Asset_Extractor
{
    public class RG_BIN_Extractor
    {
        public struct RG_Header_Data
        {
            public int file_count;
            public List<RG_Base_File_Info> RG_Base_File_Info_List = new List<RG_Base_File_Info>();
            public RG_Header_Data(int _file_count)
            {
                file_count = _file_count;
                RG_Base_File_Info_List = new List<RG_Base_File_Info>();
            }
        }
        public struct RG_FileData
        {
            public string file_name;
            public byte[] file_data;
            public RG_FileData(string _file_name, byte[] _file_data)
            {
                file_name = _file_name;
                file_data = _file_data;
            }
        }
        public struct RG_Base_File_Info
        {
            public long file_size;
            public long file_pos;
            public RG_Base_File_Info(long _file_size, long _file_pos)
            {
                file_size = _file_size;
                file_pos = _file_pos;
            }
        }
        public static RG_Header_Data BIN_Header_Get_File_Info(byte[] HeaderBinBytes)
        {

            byte[] Read_Bytes = new byte[4];
            Array.Copy(HeaderBinBytes, 0, Read_Bytes, 0, 4);
            int Header_Size = BitConverter.ToInt32(Read_Bytes, 0);
            RG_Header_Data header_Data = new RG_Header_Data(Header_Size);
            for (int i = 0; i < Header_Size; i++)
            {
                Array.Copy(HeaderBinBytes, (i * 8) + 4, Read_Bytes, 0, 4);
                int file_pos = BitConverter.ToInt32(Read_Bytes, 0);
                Array.Copy(HeaderBinBytes, (i * 8) + 8, Read_Bytes, 0, 4);
                int file_size = BitConverter.ToInt32(Read_Bytes, 0);
                header_Data.RG_Base_File_Info_List.Add(new RG_Base_File_Info(file_size, file_pos));
            }
            return header_Data;
        }
        public static void BIN_package_Get_Files(byte[] PackageBytes)
        {
            List < RG_FileData > packaged_file_list = new List < RG_FileData >();
            int file_count = BitConverter.ToInt32(PackageBytes, 0);
            for (int i = 0; i < file_count; i++)
            {
                int offset = BitConverter.ToInt32(PackageBytes, 4 + (i * 8));
                int x_size = BitConverter.ToInt16(PackageBytes, 8 + (i * 8));
                int y_size = BitConverter.ToInt16(PackageBytes, 10 + (i * 8));
            }
        }
        public static List<RG_FileData> BIN_BaseFile_Get_Files(byte[] BaseFileBytes, RG_Header_Data header_data, bool Contains_NameFile, bool Is_Encrypted)
        {
            List<RG_FileData> files_data = new List<RG_FileData>();
            List<string> file_names = new List<string>();
            for (int i = 0; i < header_data.file_count; i++)
            {
                long file_size = header_data.RG_Base_File_Info_List[i].file_size;
                long file_offset = header_data.RG_Base_File_Info_List[i].file_pos;
                byte[] data_bytes = new byte[file_size];
                Array.Copy(BaseFileBytes, file_offset, data_bytes, 0, data_bytes.Length);

                if(Is_Encrypted) data_bytes = BIN_Decrypt_Bytes(data_bytes);

                if (Contains_NameFile && i == 0)
                {
                    using (var ms = new MemoryStream(data_bytes))
                    using (var reader = new StreamReader(ms, Encoding.ASCII))
                    {
                        reader.ReadLine(); // skip count header
                        string line;
                        while ((line = reader.ReadLine()) != null)
                            file_names.Add(line);
                    }
                    //files_data.Add(new RG_FileData("BIN_Directory_File", data_bytes));
                    continue;
                }
                if (Contains_NameFile && i < file_names.Count)
                {
                    files_data.Add(new RG_FileData(file_names[i], data_bytes));
                    continue;
                }
                Console.Error.WriteLine($"Warning: no name for file index {i}, using numeric fallback");
                files_data.Add(new RG_FileData(i + "", data_bytes));
            }
            return files_data;
        }
        public static byte[] BIN_Decrypt_Bytes(byte[] data)
        {
            byte XORKey = 0x6c;
            byte XORInc = 0x35;
            for (int j = 0; j < data.Length; j++)
            {
                data[j] = (byte)(data[j] ^ XORKey);
                XORKey += XORInc;
            }
            return data;
        }
    }
}
