using System;

class Program
{
    static void Main(string[] args)
    {
        Family fam = new Family();
        fam.SetMiddle("Asukwo");
        fam.SetLast("Ekpo");
        Console.WriteLine(fam.GetFamilyInfo());

        Members member = new Members();
        member.SetMiddle("Asukwo");
        member.SetLast("Ekpo");
        member.SetFirst("George");
        Console.WriteLine(member.GetFamilyInfo());
        Console.WriteLine(member.SetFullName());

    }
}