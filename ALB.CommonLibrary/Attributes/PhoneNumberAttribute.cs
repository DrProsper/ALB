using System.ComponentModel.DataAnnotations;
using ALB.Resources;

namespace ALB.CommonLibrary.Attributes;

/// <summary>Specifies that a data field value is a well-formed phone number.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public sealed class PhoneNumberAttribute : ValidationAttribute
{
    public PhoneNumberAttribute() : base(ErrorMessagesResources.InvalidPhone) { }

    /// <summary>Determines whether the specified phone number is in a valid phone number format.</summary>
    /// <param name="value">The value to validate.</param>
    /// <returns>
    /// <see langword="true" /> if the phone number is valid; otherwise, <see langword="false" />.</returns>
    public override bool IsValid(object? value)
    {
        if (value == null)
            return true;
        if (!(value is string str))
            return false;
        ReadOnlySpan<char> readOnlySpan1 = PhoneNumberAttribute.RemoveExtension(str.Replace("+", string.Empty).AsSpan().TrimEnd());
        bool flag = false;
        ReadOnlySpan<char> readOnlySpan2 = readOnlySpan1;
        for (int index = 0; index < readOnlySpan2.Length; ++index)
        {
            if (char.IsDigit(readOnlySpan2[index]))
            {
                flag = true;
                break;
            }
        }
        if (!flag)
            return false;
        ReadOnlySpan<char> readOnlySpan3 = readOnlySpan1;
        for (int index = 0; index < readOnlySpan3.Length; ++index)
        {
            char c = readOnlySpan3[index];
            if (!char.IsDigit(c) && !char.IsWhiteSpace(c) && !"-.()".Contains(c))
                return false;
        }
        return true;
    }


#nullable disable
    private static ReadOnlySpan<char> RemoveExtension(ReadOnlySpan<char> potentialPhoneNumber)
    {
        int length1 = potentialPhoneNumber.LastIndexOf((ReadOnlySpan<char>)"ext.", StringComparison.OrdinalIgnoreCase);
        if (length1 >= 0 && PhoneNumberAttribute.MatchesExtension(potentialPhoneNumber.Slice(length1 + "ext.".Length)))
            return potentialPhoneNumber.Slice(0, length1);
        int length2 = potentialPhoneNumber.LastIndexOf((ReadOnlySpan<char>)"ext", StringComparison.OrdinalIgnoreCase);
        if (length2 >= 0 && PhoneNumberAttribute.MatchesExtension(potentialPhoneNumber.Slice(length2 + "ext".Length)))
            return potentialPhoneNumber.Slice(0, length2);
        int length3 = potentialPhoneNumber.LastIndexOf((ReadOnlySpan<char>)"x", StringComparison.OrdinalIgnoreCase);
        return length3 >= 0 && PhoneNumberAttribute.MatchesExtension(potentialPhoneNumber.Slice(length3 + "x".Length)) ? potentialPhoneNumber.Slice(0, length3) : potentialPhoneNumber;
    }

    private static bool MatchesExtension(ReadOnlySpan<char> potentialExtension)
    {
        potentialExtension = potentialExtension.TrimStart();
        if (potentialExtension.Length == 0)
            return false;
        ReadOnlySpan<char> readOnlySpan = potentialExtension;
        for (int index = 0; index < readOnlySpan.Length; ++index)
        {
            if (!char.IsDigit(readOnlySpan[index]))
                return false;
        }
        return true;
    }
}
