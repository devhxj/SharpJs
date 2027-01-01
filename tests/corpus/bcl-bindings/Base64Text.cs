using SharpJs.Web;

[Chunk("base64-text.js")]
public static class Base64Text
{
    public static string RoundTrip(int mode)
    {
        if (mode == 12) return Convert.ToBase64String((byte[])null!);
        var text = mode switch
        {
            0 => "",
            1 => " \n \r\t",
            2 => "AA==",
            3 => "/+4=",
            4 => "AI D/\n/ w =\t= ",
            5 => "AA",
            6 => "AA\fA",
            7 => "AA=Z",
            8 => "A===",
            9 => "-_==",
            10 => null,
            11 => "AAB=",
            14 => "AB==",
            15 => "/w==",
            16 => "AAA=",
            _ => "===="
        };
        var bytes = Convert.FromBase64String(text!);
        return bytes.Length.ToString() + "|" + Convert.ToBase64String(bytes);
    }
}
