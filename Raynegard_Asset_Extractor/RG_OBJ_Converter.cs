using Raynegard_Asset_Extractor;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Raynegard_Asset_Extractor
{
    public class RG_OBJ_Converter
    {
        public struct KND_ImageData : IComparable<KND_ImageData>
        {
            public string imagename;
            public int image_index;
            public int imagewidth;
            public int imageheight;
            public int CompareTo(KND_ImageData other)
            {
                return this.image_index.CompareTo(other.image_index);
            }
            public KND_ImageData(string name, int index, int width, int height)
            {
                imagename = name;
                image_index = index;
                imagewidth = width;
                imageheight = height;
            }
        }
        public struct KND_IntVector3
        {
            public int X;
            public int Y;
            public int Z;
            public KND_IntVector3(int x, int y, int z)
            {
                X = x; Y = y; Z = z;
            }
        }
        public struct KND_IntVector2
        {
            public int X;
            public int Y;
            public KND_IntVector2(int x, int y)
            {
                X = x; Y = y;
            }
        }
        public struct KND_UV
        {
            public KND_IntVector2 UV_0;
            public KND_IntVector2 UV_1;
            public KND_IntVector2 UV_2;
            public KND_UV(KND_IntVector2 uv_0, KND_IntVector2 uv_1, KND_IntVector2 uv_2)
            {
                UV_0 = uv_0; UV_1 = uv_1; UV_2 = uv_2;
            }
            public KND_UV(int uv_0_0, int uv_0_1, int uv_1_0, int uv_1_1, int uv_2_0, int uv_2_1)
            {
                UV_0 = new KND_IntVector2(uv_0_0, uv_0_1);
                UV_1 = new KND_IntVector2(uv_1_0, uv_1_1);
                UV_2 = new KND_IntVector2(uv_2_0, uv_2_1);
            }
        }
        public struct KND_polygon_Struct
        {
            public int TypeFlag;
            public KND_IntVector3 Face_Vertices;
            public KND_IntVector3 Face_UV_Index;
            public int Texture_ID;
            public string Texture_Name;
            public int Texture2_ID;
            public string Texture2_Name;
            public KND_UV Texture1_UV;
            public Vector2[] Texture1_UV_scaled;
            public KND_UV Texture2_UV;
            public Vector2[] Texture2_UV_scaled;
            public KND_IntVector3 Texture2_UV_FixedMathValues;
            public KND_IntVector3 RGB;
            public int Attribute;
            public bool complete;
            public KND_polygon_Struct()
            {
                complete = false;
                Texture_ID = -1;
                Texture2_ID = -1;
            }

        }
        public struct KND_Struct
        {
            public List<KND_ImageData> texture_image_datas = new List<KND_ImageData>();
            public List<KND_ImageData> sprite_image_datas = new List<KND_ImageData>();

            public int polygon_face_uv_counter;
            public List<KND_IntVector3> polygon_face_uv_indexs = new List<KND_IntVector3>();
            public bool ContainsData = false;
            public bool AllParsePass = true;
            public string Version = "";
            public int polygon_size = 0;
            public List<string> polygon_strings = new List<string>();
            public List<KND_polygon_Struct> polygon_structs = new List<KND_polygon_Struct>();
            public int point_size = 0;
            public List<string> point_strings = new List<string>();
            public List<Vector3> Vertices = new List<Vector3>();


            public int texture_size = 0;
            public List<string> texture_names = new List<string>();
            public int textureid_size = 0;
            public List<int> texture_ids = new List<int>();
            public int image_size = 0;
            public List<string> image_names = new List<string>();
            public int imageid_size = 0;
            public List<int> image_ids = new List<int>();
            public int sprite_size = 0;
            public List<string> sprite_entries = new List<string>();
            public KND_Struct()
            {

            }
        }
        public enum KND_Enum
        {
            skip,
            version,
            end,
            point,
            texture,
            texture_no,
            polygon,
            image,
            image_no,
            sprite
        }
        public static string Convert_To_OBJ(KND_Struct knd_struct, string objname)
        {
            //if (!(objname.Contains("field"))) return null;//temp line to only process certain data
            string obj_text = "";
            obj_text += "# OBJ converted from raynegard data" + "\n";
            obj_text += "# " + DateTime.UtcNow.ToString("o") + "\n";
            obj_text += "mtllib " + objname + ".mtl" + "\n";
            obj_text += "o " + objname + "\n";
            obj_text += "# Vertices" + "\n";
            foreach (Vector3 v3 in knd_struct.Vertices)
            {
                obj_text += "v " + v3.X + " " + v3.Y + " " + v3.Z + "\n";
                //obj_text += "v " + v3.X + " " + v3.Z + " " + v3.Y + "\n";
            }
            obj_text = obj_text + "# Texture Coordinates (UVs)" + "\n";

            int uv_index_counter = 1;
            for (int i = 0; i < knd_struct.polygon_structs.Count; i++)
            {
                KND_polygon_Struct polygon = knd_struct.polygon_structs[i];
                obj_text += "vt " + polygon.Texture1_UV_scaled[0].X + " " + (1 - polygon.Texture1_UV_scaled[0].Y) + "\n";
                obj_text += "vt " + polygon.Texture1_UV_scaled[1].X + " " + (1 - polygon.Texture1_UV_scaled[1].Y) + "\n";
                obj_text += "vt " + polygon.Texture1_UV_scaled[2].X + " " + (1 - polygon.Texture1_UV_scaled[2].Y) + "\n";
                knd_struct.polygon_face_uv_indexs.Add(new KND_IntVector3(uv_index_counter, uv_index_counter + 1, uv_index_counter + 2));
                uv_index_counter += 3;
            }


            obj_text += "# Faces" + "\n";
            int current_texture_id = -1;
            int counter = 0;
            foreach (KND_polygon_Struct polygon in knd_struct.polygon_structs)
            {
                if (current_texture_id != polygon.Texture_ID)
                {
                    current_texture_id = polygon.Texture_ID;
                    //obj_text += "usemtl " + knd_struct.texture_names[polygon.Texture_ID] + "\n";
                    obj_text += "usemtl " + "RG_" + knd_struct.texture_ids[current_texture_id] + "_MI" + "\n";
                }
                //obj_text += "f " + (polygon.Face.X + 1) +" " + (polygon.Face.Y + 1) + " " + (polygon.Face.Z + 1) + "\n";
                obj_text += "f " + (polygon.Face_Vertices.X + 1) + "/" + knd_struct.polygon_face_uv_indexs[counter].X + " " + (polygon.Face_Vertices.Y + 1) + "/" + knd_struct.polygon_face_uv_indexs[counter].Y + " " + (polygon.Face_Vertices.Z + 1) + "/" + knd_struct.polygon_face_uv_indexs[counter].Z + "\n";
                //obj_text += "f " + (polygon.Face.X + 1) + "/" + (polygon.Face.X + 1) + " " + (polygon.Face.Z + 1) + "/" + (polygon.Face.Z + 1) + " " + (polygon.Face.Y + 1) + "/" + (polygon.Face.Y + 1) + "\n";

                counter++;
            }
            if (knd_struct.Vertices.Count < 1 || knd_struct.polygon_structs.Count < 1) return null;
            return obj_text;
        }
        public static string Convert_To_MTL(KND_Struct knd_struct, string mtlname)
        {
            if (knd_struct.textureid_size < 1) return null;
            string metl_string = "";
            for (int i = 0; i < knd_struct.textureid_size; i++)
            {
                //metl_string += "newmtl " + knd_struct.texture_names[i] + "\n";
                metl_string += "newmtl " + "RG_" + knd_struct.texture_ids[i] + "_MI" + "\n";
                metl_string += "Kd 1.0 1.0 1.0" + "\n";
                metl_string += "map_Kd " + "../texture/" + knd_struct.texture_ids[i] + ".png" + "\n";
                metl_string += "\n";
            }
            return metl_string;
        }
        public static KND_Struct ProcessData(List<string> Filestrings, List<KND_ImageData> texture_data, List<KND_ImageData> sprite_data)
        {
            int linenum = 0;
            KND_Struct knd_struct = new KND_Struct();
            knd_struct.AllParsePass = true;
            knd_struct.texture_image_datas = texture_data;
            knd_struct.sprite_image_datas = sprite_data;

            while (linenum < Filestrings.Count)
            {
                switch (CheckLine(Filestrings[linenum]))
                {
                    case KND_Enum.skip:
                        linenum++;
                        continue;

                    case KND_Enum.version:
                        linenum++;
                        knd_struct.Version = Filestrings[linenum];
                        linenum++;
                        continue;
                    case KND_Enum.end:
                        linenum++;
                        break;

                    case KND_Enum.polygon:
                        linenum++;
                        if (!KND_Entry_Get_Amount(Filestrings[linenum], out int polygon_amount))
                        {
                            Console.WriteLine("Failed to process polygon");
                            knd_struct.AllParsePass = false;
                            return new KND_Struct();
                        }
                        linenum++;
                        knd_struct.polygon_size = polygon_amount;
                        for (int i = 0; i < polygon_amount * 8; i++)
                        {
                            knd_struct.polygon_strings.Add(Filestrings[linenum]);
                            linenum++;
                        }
                        continue;
                    case KND_Enum.texture:
                        linenum++;
                        if (!KND_Entry_Get_Amount(Filestrings[linenum], out int texture_amount))
                        {
                            Console.WriteLine("Failed to Process Texture");
                            knd_struct.AllParsePass = false;
                            return new KND_Struct();
                        }
                        linenum++;
                        knd_struct.texture_size = texture_amount;
                        for (int i = 0; i < texture_amount; i++)
                        {
                            knd_struct.texture_names.Add(Filestrings[linenum]);
                            linenum++;
                        }
                        continue;

                    case KND_Enum.texture_no:
                        linenum++;
                        if (!KND_Entry_Get_Amount(Filestrings[linenum], out int textureid_amount))
                        {
                            Console.WriteLine("Failed to Process TextureID");
                            knd_struct.AllParsePass = false;
                            return new KND_Struct();
                        }
                        linenum++;
                        knd_struct.textureid_size = textureid_amount;
                        for (int i = 0; i < textureid_amount; i++)
                        {
                            bool parsetry = int.TryParse(Filestrings[linenum], out int textureid_index);
                            if (!parsetry)
                            {
                                Console.WriteLine("Failed to Process TextureID2");
                                knd_struct.AllParsePass = false;
                                return new KND_Struct();
                            }
                            knd_struct.texture_ids.Add(textureid_index);
                            linenum++;
                        }
                        continue;
                    case KND_Enum.point:
                        linenum++;
                        if (!KND_Entry_Get_Amount(Filestrings[linenum], out int point_count))
                        {
                            Console.WriteLine("Failed to Process Point");
                            knd_struct.AllParsePass = false;
                            return new KND_Struct();
                        }
                        linenum++;
                        knd_struct.point_size = point_count;
                        for (int i = 0; i < point_count; i++)
                        {
                            knd_struct.point_strings.Add(Filestrings[linenum]);
                            linenum++;
                        }
                        continue;

                    case KND_Enum.image:
                        linenum++;
                        if (!KND_Entry_Get_Amount(Filestrings[linenum], out int image_amount))
                        {
                            Console.WriteLine("Failed to Process Image");
                            knd_struct.AllParsePass = false;
                            return new KND_Struct();
                        }
                        linenum++;
                        knd_struct.image_size = image_amount;
                        for (int i = 0; i < image_amount; i++)
                        {
                            knd_struct.image_names.Add(Filestrings[linenum]);
                            linenum++;
                        }
                        continue;
                    case KND_Enum.image_no:
                        linenum++;
                        if (!KND_Entry_Get_Amount(Filestrings[linenum], out int imageid_amount))
                        {
                            Console.WriteLine("Failed to process imageid");
                            knd_struct.AllParsePass = false;
                            return new KND_Struct();
                        }
                        linenum++;
                        knd_struct.imageid_size = imageid_amount;
                        for (int i = 0; i < imageid_amount; i++)
                        {
                            bool parsetry = int.TryParse(Filestrings[linenum], out int imageid_index);
                            if (!parsetry)
                            {
                                Console.WriteLine("Failed to process imageid");
                                knd_struct.AllParsePass = false;
                                return new KND_Struct();
                            }
                            knd_struct.image_ids.Add(imageid_index);
                            linenum++;
                        }
                        continue;

                    case KND_Enum.sprite:
                        linenum++;
                        if (!KND_Entry_Get_Amount(Filestrings[linenum], out int sprite_amount))
                        {
                            Console.WriteLine("Failed to process sprite");
                            knd_struct.AllParsePass = false;
                            return new KND_Struct();
                        }
                        linenum++;
                        knd_struct.sprite_size = sprite_amount;
                        for (int i = 0; i < sprite_amount * 3; i++)
                        {
                            knd_struct.sprite_entries.Add(Filestrings[linenum]);
                            linenum++;
                        }
                        continue;

                    default:
                        linenum++;
                        continue;
                }
            }
            knd_struct.polygon_structs = KND_Parse_Polygons(knd_struct);
            knd_struct.Vertices = KND_Parse_Vertices(knd_struct.point_strings);
            return knd_struct;
        }
        public static List<Vector3> KND_Parse_Vertices(List<string> point_strings)
        {
            List<Vector3> vertices = new List<Vector3>();
            foreach (string vertex_string in point_strings)
            {
                char[] separators = { ' ' };
                float[] floats = Array.ConvertAll(vertex_string.Split(separators, StringSplitOptions.RemoveEmptyEntries), float.Parse);
                if (floats.Length != 3) return vertices;
                vertices.Add(new Vector3(floats[0], floats[1], floats[2]));
            }
            return vertices;
        }
        public static bool KND_Entry_Get_Amount(string line, out int Amount)
        {
            bool success = int.TryParse(line, out Amount);
            return success;
        }
        public static KND_Enum CheckLine(string line)
        {

            string[] enumNames = Enum.GetNames(typeof(KND_Enum));
            List<string> enumNames_list = enumNames.OrderByDescending(name => name.Length).ToList();
            enumNames_list.OrderByDescending(name => name.Length);
            foreach (string enumName in enumNames_list)
            {
                string foundName = enumNames_list.FirstOrDefault(name => line.Contains(name, StringComparison.OrdinalIgnoreCase));
                if (foundName != null) return Enum.Parse<KND_Enum>(foundName, true);
            }
            return KND_Enum.skip;
        }
        public static List<KND_polygon_Struct> KND_Parse_Polygons(KND_Struct knd_struct)
        {
            List<KND_polygon_Struct> polygon_list = new List<KND_polygon_Struct>();
            for (int i = 0; i < knd_struct.polygon_size; i++)
            {
                List<string> polygonstring = knd_struct.polygon_strings.GetRange(i * 8, 8);
                polygon_list.Add(KND_Parse_Polygon(polygonstring, knd_struct));
            }
            return polygon_list;
        }
        public static KND_polygon_Struct KND_Parse_Polygon(List<string> polygon_string, KND_Struct knd)
        {
            KND_polygon_Struct new_polygon = new KND_polygon_Struct();
            int.TryParse(polygon_string[0], out int type);
            new_polygon.TypeFlag = type;

            char[] separators = { ' ' };

            string face_string = polygon_string[1];
            int[] face_array = Array.ConvertAll(face_string.Split(separators, StringSplitOptions.RemoveEmptyEntries), int.Parse);
            if (face_array.Length != 3) return new_polygon;
            new_polygon.Face_Vertices = new KND_IntVector3(face_array[0], face_array[1], face_array[2]);

            string textureid_string = polygon_string[2];
            int[] textureidArray = Array.ConvertAll(textureid_string.Split(separators, StringSplitOptions.RemoveEmptyEntries), int.Parse);
            int textureid_int = textureidArray[0];// = int.Parse(textureidArray[0]);
                                                  //if (!(textureidArray.Length > 0)) return new_polygon;
            new_polygon.Texture_ID = textureid_int;

            List<string> uvlines = new List<string>() { polygon_string[3], polygon_string[4], polygon_string[5] };
            new_polygon = Parse_KND_UVLines(uvlines, new_polygon);
            new_polygon.Texture1_UV_scaled = ScaleUV_values_to_imagedata(new_polygon.Texture1_UV, knd, new_polygon.Texture_ID);

            string rgb_string = polygon_string[6];
            int[] rgb_array = Array.ConvertAll(rgb_string.Split(separators, StringSplitOptions.RemoveEmptyEntries), int.Parse);
            if (face_array.Length != 3) return new_polygon;
            new_polygon.RGB = new KND_IntVector3(rgb_array[0], rgb_array[1], rgb_array[2]);

            int.TryParse(polygon_string[0], out int attribute);
            new_polygon.Attribute = attribute;

            return new_polygon;
        }
        public static Vector2[] ScaleUV_values_to_imagedata(KND_UV uvs, KND_Struct knd, int imageid)
        {
            Vector2[] scaled_uvs = new Vector2[3];

            int index = Get_ImageData_EntryIndex_byIndex(knd.texture_image_datas, imageid, knd);
            int width = knd.texture_image_datas[index].imagewidth;
            int height = knd.texture_image_datas[index].imageheight;

            scaled_uvs[0] = new Vector2(Math.Clamp((float)uvs.UV_0.X / (float)width, 0, 1), Math.Clamp((float)uvs.UV_0.Y / (float)height, 0, 1));
            scaled_uvs[1] = new Vector2(Math.Clamp((float)uvs.UV_1.X / (float)width, 0, 1), Math.Clamp((float)uvs.UV_1.Y / (float)height, 0, 1));
            scaled_uvs[2] = new Vector2(Math.Clamp((float)uvs.UV_2.X / (float)width, 0, 1), Math.Clamp((float)uvs.UV_2.Y / (float)height, 0, 1));

            return scaled_uvs;
        }
        public static KND_polygon_Struct Parse_KND_UVLines(List<string> uvline_strings, KND_polygon_Struct polygon)
        {
            int[][] intvalues = new int[3][];
            for (int i = 0; i < 3; i++)
            {
                intvalues[i] = Parse_KND_UVLine(uvline_strings[i]);
                if (intvalues[i].Length < 2) return polygon;
            }
            KND_UV t1_uv = new KND_UV(intvalues[0][0], intvalues[0][1], intvalues[1][0], intvalues[1][1], intvalues[2][0], intvalues[2][1]);
            polygon.Texture1_UV = t1_uv;
            if (intvalues[1].Length != 5) return polygon;
            KND_UV t2_uv = new KND_UV(intvalues[0][2], intvalues[0][3], intvalues[1][2], intvalues[1][3], intvalues[2][2], intvalues[2][3]);
            polygon.Texture1_UV = t2_uv;
            polygon.Texture2_UV_FixedMathValues = new KND_IntVector3(intvalues[0][4], intvalues[1][4], intvalues[2][4]);
            return polygon;
        }
        public static KND_Struct Make_Imagedatas(KND_Struct knd_struct, string texturepath, string spritepath)
        {
            knd_struct.texture_image_datas = Make_ImageData(texturepath);
            knd_struct.sprite_image_datas = Make_ImageData(spritepath);
            return knd_struct;
        }
        public static List<KND_ImageData> Make_ImageData(string imagepath)
        {

            List<KND_ImageData> image_datas = new List<KND_ImageData>();
            string[] ImageFiles = Directory.GetFiles(imagepath, "*.png");
            foreach (string file in ImageFiles)
            {
                // Open a stream to avoid locking the file unnecessarily
                using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read))
                using (System.Drawing.Image img = System.Drawing.Image.FromStream(fs, false, false)) // false, false skip data validation for speed
                {
                    //Console.WriteLine($"{Path.GetFileName(file)}: {img.Width}x{img.Height}");
                    string imagename = Path.GetFileNameWithoutExtension(file);
                    int imageindex = int.Parse(imagename);
                    int imagewidth = img.Width;
                    int imageheight = img.Height;
                    image_datas.Add(new KND_ImageData(imagename, imageindex, imagewidth, imageheight));
                }
            }
            image_datas.Sort();
            return image_datas;
        }
        public static List<KND_ImageData> ExtractImageDimensions(List<RG_BIN_Extractor.RG_FileData> rg_image_bin)
        {

            List<KND_ImageData> image_datas = new List<KND_ImageData>();
            for (int i = 0; i < rg_image_bin.Count; i++)
            {
                string imagename = "" + i;
                int imageindex = i;
                int X_size = BitConverter.ToUInt16(rg_image_bin[i].file_data, 2);
                int Y_size = BitConverter.ToUInt16(rg_image_bin[i].file_data, 4);
                image_datas.Add(new KND_ImageData(imagename, imageindex, X_size, Y_size));
            }
            return image_datas;
        }
        public static int Get_ImageData_EntryIndex_byIndex(List<KND_ImageData> image_datas, int file_index, KND_Struct knd)
        {
            return image_datas.FindIndex(x => x.image_index == knd.texture_ids[file_index]);
        }
        public static int[] Parse_KND_UVLine(string uvline_string)
        {
            char[] separators = { ' ' };
            int[] IntArray = Array.ConvertAll(uvline_string.Split(separators, StringSplitOptions.RemoveEmptyEntries), int.Parse);
            if (!(IntArray.Length == 2 || IntArray.Length == 5)) return new int[0];
            return new int[2] { IntArray[0], IntArray[1] };
            return IntArray;
        }
    }
}

