using System.ComponentModel.DataAnnotations;
using ALB.Resources;

namespace ALB.CommonLibrary.Attributes;

/// <summary>Validates an email address.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]

public sealed class EmailAttribute : ValidationAttribute
{
    /// <summary>Initializes a new instance of the
    /// <see cref="T:System.ComponentModel.DataAnnotations.EmailAddressAttribute" /> class.
    /// </summary>
    public EmailAttribute() : base(ErrorMessagesResources.InvalidEmailAddress) { }

    /// <summary>Determines whether the specified value matches the pattern of a valid email address.</summary>
    /// <param name="value">The value to validate.</param>
    /// <returns>
    /// <see langword="true" /> if the specified value is valid or <see langword="null" />; otherwise, <see langword="false" />.</returns>
    public override bool IsValid(object? value)
    {
        if (value == null)
            return true;
        if (!(value is string str))
            return false;
        int num = str.IndexOf('@');
        return num > 0 && num != str.Length - 1 && num == str.LastIndexOf('@');
    }

}
