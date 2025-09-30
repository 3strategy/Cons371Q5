namespace Cons371Q5;

/// <summary>
/// solution to Q5 bagrut 371 קיץ תשפ"ג
/// </summary>
public partial class Parking
{
    // using partial enables spiltting the class to 2 files 
    // question file and solution file.
    // ב1
    public int Total() => inn.Diff(@out);

}
internal class Program
{

    //untested
    static void Main(string[] args)
    {
    }

    /// <summary>
    /// Q5 סעיף א
    /// </summary>
    /// <param name="cars"></param>
    public static void First(Parking[] cars)
    {
        Parking best = cars[0];
        foreach (Parking pObj in cars)
            if (pObj.GetIn().Before(best.GetIn()))
                best = pObj;

        Console.WriteLine(best.GetId());
    }

    public static int SumMoney(Parking[] cars)
    {
        int sum = 0;

        foreach (var p in cars)
        {
            int time = Math.Max(0, p.Total() - 120);
            sum += time;
        }

        return sum;
    }

}
