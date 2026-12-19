public static class PhoneNumber
{
    public static (bool IsNewYork, bool IsFake, string LocalNumber) Analyze(string phoneNumber)
    {
        string[] cutPhoneNumber = phoneNumber.Split("-");
        bool isNewYork = cutPhoneNumber[0] == "212";
        bool isFake = cutPhoneNumber[1] == "555";
        return (isNewYork, isFake, cutPhoneNumber[2]);
        throw new NotImplementedException($"Please implement the (static) PhoneNumber.Analyze() method");
    }

    public static bool IsFake((bool IsNewYork, bool IsFake, string LocalNumber) phoneNumberInfo)
    {
        return phoneNumberInfo.IsFake;
        throw new NotImplementedException($"Please implement the (static) PhoneNumber.IsFake() method");
    }
}
