using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using ALB.Resources;

namespace ALB.CommonLibrary.Attributes;

/// <summary>Specifies the maximum length of array or string data allowed in a property.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public class MaxStringLenghAttribute : ValidationAttribute
{
    private static string DefaultErrorMessageString => ErrorMessagesResources.Field_maximum_lenght;

    /// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DataAnnotations.MaxLengthAttribute" />
    /// class based on the <paramref name="length" /> parameter.</summary>
    /// <param name="length">The maximum allowable length of array or string data.</param>
    [RequiresUnreferencedCode("Uses reflection to get the 'Count' property on types that don't implement ICollection. This 'Count' property may be trimmed. Ensure it is preserved.")]
    public MaxStringLenghAttribute(int length)
        : base((Func<string>)(() => DefaultErrorMessageString))
    {
        this.Length = length;
    }

    /// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DataAnnotations.MaxLengthAttribute" /> class.</summary>
    [RequiresUnreferencedCode("Uses reflection to get the 'Count' property on types that don't implement ICollection. This 'Count' property may be trimmed. Ensure it is preserved.")]
    public MaxStringLenghAttribute()
        : base((Func<string>)(() => DefaultErrorMessageString))
    {
        this.Length = -1;
    }

    /// <summary>Gets the maximum allowable length of the array or string data.</summary>
    /// <returns>The maximum allowable length of the array or string data.</returns>
    public int Length { get; }
    
    /// <summary>Determines whether a specified object is valid.</summary>
    /// <param name="value">The object to validate.</param>
    /// <exception cref="T:System.InvalidOperationException">Length is zero or less than negative one.</exception>
    /// <returns>
    /// <see langword="true" /> if the value is null, or if the value is less than or equal to the specified maximum length; otherwise, <see langword="false" />.</returns>
    [UnconditionalSuppressMessage("ReflectionAnalysis", "IL2026:RequiresUnreferencedCode", Justification = "The ctors are marked with RequiresUnreferencedCode.")]
    public override bool IsValid(object? value)
    {
        EnsureLegalLengths();
        if (value == null)
            return true;
        var count = 0;
        if (value is string str)
            count = str.Length;
        //else if (!CountPropertyHelper.TryGetCount(value, out count))
        //    throw new InvalidCastException(SR.Format(SR.LengthAttribute_InvalidValueType, (object)value.GetType()));
        return -1 == this.Length || count <= this.Length;
    }

    /// <summary>Applies formatting to a specified error message.</summary>
    /// <param name="name">The name to include in the formatted string.</param>
    /// <returns>A localized string to describe the maximum acceptable length.</returns>
    public override string FormatErrorMessage(string name) => string.Format((IFormatProvider)CultureInfo.CurrentCulture, this.ErrorMessageString, (object)name, (object)this.Length);

    private void EnsureLegalLengths()
    {
        if (this.Length is 0 or < -1)
            throw new InvalidOperationException(DefaultErrorMessageString);
    }

}
