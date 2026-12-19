public static class Leap
{
    public static bool IsLeapYear(int year)
    {
        int yearDiv = year % 4;
        int yearDivForCent = year % 400;
        int yearDivCent = year % 100;
        if (yearDiv == 0)
        {
            if(yearDivCent == 0){
                if(yearDivForCent == 0)
                    return true;
                else 
                    return false;
            } else
                return true;
        } else
        {
            return false;
        }
        throw new NotImplementedException("You need to implement this method.");
    }
}