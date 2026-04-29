using Raynegard_Asset_Extractor;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.Intrinsics.Wasm;
using System.Text;

Console.Write("Enter RG Directory (default: C:\\Program Files (x86)\\Raynegard): ");
string input1 = Console.ReadLine();
string RG_Directory = string.IsNullOrWhiteSpace(input1) ? "C:\\Program Files (x86)\\Raynegard" : input1;

string defaultOutput = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
    "ExtractedAssets"
);

Console.Write($"Enter Output Directory (default: {defaultOutput}): ");
string input2 = Console.ReadLine();
string Output_Directory = string.IsNullOrWhiteSpace(input2) ? defaultOutput : input2;

string RG_Data = RG_Directory + "\\data";

RG_Main.Extract_CockpitDefine(RG_Data, Output_Directory);


string[] RG_Data_Files = Directory.GetFiles(RG_Data);

RG_Main.SortOut_BIN_SSF(RG_Data_Files,out List<string> RG_BIN_Files, out List<string> RG_SSF_Files);

RG_Main.Convert_SSF_Files(RG_SSF_Files, Output_Directory);

List<string> RG_BIN_Header_Files = RG_Main.SortOut_BIN_HeaderFiles(RG_BIN_Files);

FileDump file_dump = RG_Main.Extract_BIN(RG_BIN_Header_Files, Output_Directory);

RG_Main.ProcessBinFiles(file_dump);
public struct FileDump
{
    public FileCollection Bitmap = new FileCollection();
    public FileCollection Cockpit = new FileCollection();
    public FileCollection EtcImage = new FileCollection();
    public FileCollection Mapdata = new FileCollection();
    public FileCollection Npcdata = new FileCollection();
    public FileCollection Palette = new FileCollection();
    public FileCollection Pattern = new FileCollection();
    public FileCollection Point = new FileCollection();
    public FileCollection Sedata = new FileCollection();
    public FileCollection Seqence = new FileCollection();
    public FileCollection Sprite = new FileCollection();
    public FileCollection Textdata = new FileCollection();
    public FileCollection Texture = new FileCollection();
    public FileDump()
    {

    }

}
public struct FileCollection
{
    public List<RG_BIN_Extractor.RG_FileData> Files = new List<RG_BIN_Extractor.RG_FileData>();
    public string Directory;
    public FileCollection()
    {

    }
}
