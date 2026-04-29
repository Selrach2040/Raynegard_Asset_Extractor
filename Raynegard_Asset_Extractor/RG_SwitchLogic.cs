using Raynegard_Asset_Extractor;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Raynegard_Asset_Extractor
{
    public class RG_SwitchLogic
    {
        public static int BinHeaderSwitch(string BinHeaderName)
        {
            switch (BinHeaderName)
            {
                case "bitmapdatah":
                    return 0;
                case "cockpitdatah":
                    return 1;
                case "etcimageh":
                    return 2;
                case "mapdatah":
                    return 3;
                case "npcdatah":
                    return 4;
                case "paletteh":
                    return 5;
                case "patternh":
                    return 6;
                case "pointh":
                    return 7;
                case "sedatah":
                    return 8;
                case "seqenceh":
                    return 9;
                case "spriteh":
                    return 10;
                case "textdatah":
                    return 11;
                case "textureh":
                    return 12;
                default:
                    return -1;
            }
        }
        public static bool IsEncrypted(int SwitchInt)
        {
            switch (SwitchInt)
            {
                case 3:
                case 4:
                case 8:
                case 11:
                    return true;
                default:
                    return false;
            }
        }
        public static bool HasDirectory(int SwitchInt)
        {
            switch (SwitchInt)
            {
                case 3:
                case 4:
                case 11:
                    return true;
                default:
                    return false;
            }
        }
        public static void FileDump_Enter(int SwitchInt, ref FileDump file_dump, List<RG_BIN_Extractor.RG_FileData> basefiles, string new_file_output_directory)
        {
            switch (SwitchInt)
            {
                case 0:
                    file_dump.Bitmap.Files = basefiles;
                    file_dump.Bitmap.Directory = new_file_output_directory;
                    break;
                case 1:
                    file_dump.Cockpit.Files = basefiles;
                    file_dump.Cockpit.Directory = new_file_output_directory;
                    break;
                case 2:
                    file_dump.EtcImage.Files = basefiles;
                    file_dump.EtcImage.Directory = new_file_output_directory;
                    break;
                case 3:
                    file_dump.Mapdata.Files = basefiles;
                    file_dump.Mapdata.Directory = new_file_output_directory;
                    break;
                case 4:
                    file_dump.Npcdata.Files = basefiles;
                    file_dump.Npcdata.Directory = new_file_output_directory;
                    break;
                case 5:
                    file_dump.Palette.Files = basefiles;
                    file_dump.Palette.Directory = new_file_output_directory;
                    break;
                case 6:
                    file_dump.Pattern.Files = basefiles;
                    file_dump.Pattern.Directory = new_file_output_directory;
                    break;
                case 7:
                    file_dump.Point.Files = basefiles;
                    file_dump.Point.Directory = new_file_output_directory;
                    break;
                case 8:
                    file_dump.Sedata.Files = basefiles;
                    file_dump.Sedata.Directory = new_file_output_directory;
                    break;
                case 9:
                    file_dump.Seqence.Files = basefiles;
                    file_dump.Seqence.Directory = new_file_output_directory;
                    break;
                case 10:
                    file_dump.Sprite.Files = basefiles;
                    file_dump.Sprite.Directory = new_file_output_directory;
                    break;
                case 11:
                    file_dump.Textdata.Files = basefiles;
                    file_dump.Textdata.Directory = new_file_output_directory;
                    break;
                case 12:
                    file_dump.Texture.Files = basefiles;
                    file_dump.Texture.Directory = new_file_output_directory;
                    break;
                default:
                    break;
            }
        }
    }
}
