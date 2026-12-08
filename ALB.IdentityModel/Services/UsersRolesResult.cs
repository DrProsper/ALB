using System.Globalization;

namespace ALB.IdentityModel.Services;

public class UsersRolesResult
{
    private static readonly UsersRolesResult success = new() { Succeeded = true };
    private readonly List<string> errors = [];

    /// <summary>
    /// Flag indicating whether if the operation succeeded or not.
    /// </summary>
    public bool Succeeded { get; protected set; }

    /// <summary>
    /// An instances containing errors that occurred during the operation.
    /// </summary>
    public IEnumerable<string> Errors => errors;

    /// <summary>
    /// Returns an <see cref="UsersRolesResult&lt;T&gt;"/> indicating a successful identity operation.
    /// </summary>
    public UsersRolesResult Success => success;

    internal static UsersRolesResult Failed(List<string>? errors)
    {
        var result = new UsersRolesResult { Succeeded = false };
        if (errors != null)
        {
            result.errors.AddRange(errors);
        }
        return result;
    }

    /// <summary>
    /// Converts the value of the current <see cref="UsersRolesResult&lt;T&gt;"/> object to its equivalent string representation.
    /// </summary>
    /// <returns>A string representation of the current <see cref="UsersRolesResult&lt;T&gt;"/> object.</returns>
    /// <remarks>
    /// If the operation was successful the ToString() will return "Succeeded" otherwise it returned
    /// "Failed : " followed by a comma-delimited list of error codes from its <see cref="Errors"/> collection, if any.
    /// </remarks>
    public override string ToString()
    {
        return Succeeded ?
               "Succeeded" :
               string.Format(CultureInfo.InvariantCulture, "{0} : {1}",
                   "Failed", string.Join(",", Errors.Select(x => x).ToList()));
    }
}