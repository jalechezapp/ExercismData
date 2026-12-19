public static class LineUp
{
    public static string Format(string name, int number)
    {
        string suffix = "";
        List<char> chiffres = number.ToString().ToList();
        int nbChiffres = chiffres.Count() - 1;
        if(number < 10){
            suffix = number switch
            {
                1 => "st",
                2 => "nd",
                3 => "rd",
                _ => "th"
            };
        } else if(chiffres[nbChiffres - 1] != '1'){
            Console.WriteLine(chiffres[1]);
            suffix = chiffres[nbChiffres] switch
            {
                '1' => "st",
                '2' => "nd",
                '3' => "rd",
                _ => "th"
            };
            
        } else
        {
            suffix = "th";
        }
        return $"{name}, you are the {number}{suffix} customer we serve today. Thank you!";
        throw new NotImplementedException("You need to implement this method.");
    }
}
