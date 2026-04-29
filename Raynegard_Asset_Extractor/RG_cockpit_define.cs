using System;
using System.Collections.Generic;
using System.Text;

namespace Raynegard_Asset_Extractor
{
    public class RG_cockpit_define
    {
        public static void Print_cockpit_define(string path)
        {
            byte[] define_bytes = File.ReadAllBytes(path);
            int datasize = BitConverter.ToInt32(define_bytes, 12);//the 4th int is the remaining size of the data
            int bytesremaining = define_bytes.Length - 16;
            if (datasize != bytesremaining)
            {
                Console.WriteLine("wrong cockpit define size");

            }
            Console.WriteLine("actual bytes remaining : " + bytesremaining + " datasize: " + datasize);
            int definestotal = bytesremaining / 24;
            for (int i = 0; i < definestotal; i++)
            {
                Console.WriteLine("Define : " + i);
                int int0 = BitConverter.ToInt32(define_bytes, 16 + 0 + i * 24);
                int int1 = BitConverter.ToInt32(define_bytes, 16 + 4 + i * 24);
                int int2 = BitConverter.ToInt32(define_bytes, 16 + 8 + i * 24);
                int int3 = BitConverter.ToInt32(define_bytes, 16 + 12 + i * 24);
                int int4 = BitConverter.ToInt32(define_bytes, 16 + 16 + i * 24);
                int int5 = BitConverter.ToInt32(define_bytes, 16 + 20 + i * 24);
                Console.WriteLine("Data : " + int0 + " " + int1 + " " + int2 + " " + int3 + " " + int4 + " " + int5 + " ");
            }

        }
        public static void Write_cockpit_define(string path, string path_out)
        {
            byte[] define_bytes = File.ReadAllBytes(path);
            int datasize = BitConverter.ToInt32(define_bytes, 12);//the 4th int is the remaining size of the data
            int bytesremaining = define_bytes.Length - 16;
            string textstrings = "";
            if (datasize != bytesremaining)
            {
                Console.WriteLine("wrong cockpit define size");

            }
            textstrings += "actual bytes remaining : " + bytesremaining + " datasize: " + datasize + "\n";
            int definestotal = bytesremaining / 24;
            for (int i = 0; i < definestotal; i++)
            {
                textstrings += "Define : " + i + " ByteLocation: " + i * 24 + "\n";
                int int0 = BitConverter.ToInt32(define_bytes, 16 + 0 + i * 24);
                int int1 = BitConverter.ToInt32(define_bytes, 16 + 4 + i * 24);
                int int2 = BitConverter.ToInt32(define_bytes, 16 + 8 + i * 24);
                int int3 = BitConverter.ToInt32(define_bytes, 16 + 12 + i * 24);
                int int4 = BitConverter.ToInt32(define_bytes, 16 + 16 + i * 24);
                int int5 = BitConverter.ToInt32(define_bytes, 16 + 20 + i * 24);
                textstrings += "Data : " + int0 + " " + int1 + " " + int2 + " " + int3 + " " + int4 + " " + int5 + " " + "\n";
            }
            File.WriteAllText(path_out, textstrings);

        }
        public static void Write_cockpit_define2(string path, string path_out)
        {
            int CockpitDefine_Count = 35;
            byte[] define_bytes = File.ReadAllBytes(path);
            int datasize = BitConverter.ToInt32(define_bytes, 12);//the 4th int is the remaining size of the data
            int bytesremaining = define_bytes.Length - 16;
            string textstrings = "";


            if (datasize != bytesremaining)
            {
                Console.WriteLine("wrong cockpit define size");

            }
            //textstrings += "actual bytes remaining : " + bytesremaining + " datasize: " + datasize + "\n";

            for (int i = 0; i < CockpitDefine_Count; i++)
            {
                RG_ProgressTracker.ProgressUpdate(i+1, CockpitDefine_Count, "CockpitDefine");

                textstrings += "Define : " + i + " ByteLocation: " + i * 24 + "\n";
                int rect_count = BitConverter.ToInt32(define_bytes, 16 + 0 + i * 24);
                int uvs_count = BitConverter.ToInt32(define_bytes, 16 + 4 + i * 24);
                int element_count = BitConverter.ToInt32(define_bytes, 16 + 8 + i * 24);
                int rect_offset = BitConverter.ToInt32(define_bytes, 16 + 12 + i * 24);
                int uvs_offset = BitConverter.ToInt32(define_bytes, 16 + 16 + i * 24);
                int indicies_offset = BitConverter.ToInt32(define_bytes, 16 + 20 + i * 24);
                textstrings += "Rects : " + rect_count + " Uvs : " + uvs_count + " Indicies : " + element_count + "\n";
                textstrings += "Rects: " + "\n";
                int definestartbytesoffset = 16;
                for (int rect_i = 0; rect_i < rect_count; rect_i++)
                {
                    textstrings += "    ";
                    textstrings += " left: " + BitConverter.ToInt32(define_bytes, rect_offset + definestartbytesoffset + 0 + (rect_i * 16));
                    textstrings += " top: " + BitConverter.ToInt32(define_bytes, rect_offset + definestartbytesoffset + 4 + (rect_i * 16));
                    textstrings += " width: " + BitConverter.ToInt32(define_bytes, rect_offset + definestartbytesoffset + 8 + (rect_i * 16));
                    textstrings += " heigth: " + BitConverter.ToInt32(define_bytes, rect_offset + definestartbytesoffset + 12 + (rect_i * 16));
                    textstrings += "\n";
                }
                textstrings += "UVs: " + "\n";
                for (int uvs_i = 0; uvs_i < uvs_count; uvs_i++)
                {
                    textstrings += "    ";
                    textstrings += " x: " + BitConverter.ToInt32(define_bytes, uvs_offset + definestartbytesoffset + 0 + (uvs_i * 8));
                    textstrings += " y: " + BitConverter.ToInt32(define_bytes, uvs_offset + definestartbytesoffset + 4 + (uvs_i * 8));
                    textstrings += "\n";

                }
                textstrings += "Indicies: " + "\n";
                for (int indicies_i = 0; indicies_i < element_count; indicies_i++)
                {
                    textstrings += "    ";
                    textstrings += " x: " + BitConverter.ToInt32(define_bytes, indicies_offset + definestartbytesoffset + 0 + (indicies_i * 8));
                    textstrings += " y: " + BitConverter.ToInt32(define_bytes, indicies_offset + definestartbytesoffset + 4 + (indicies_i * 8));
                    textstrings += "\n";

                }
                textstrings += "\n";
            }
            Directory.CreateDirectory(Path.GetDirectoryName(path_out));
            File.WriteAllText(path_out, textstrings);

        }
    }
}
