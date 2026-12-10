namespace MCACS;

public class Block
{
    public List<string> Allowdlls {set; get;} = ["winmm.dll","user32.dll","gdi32.dll","opengl32.dll"];
    public Dictionary<string, UInt128> RiskScores { get; set; } = [];
}