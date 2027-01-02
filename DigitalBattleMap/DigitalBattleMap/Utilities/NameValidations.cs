using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalBattleMap.Utilities;

public static class NameValidations
{
    public static bool ValidateName(string name, List<string> existingNames, out string errorMessage)
    {
        errorMessage = "";
        if (name == null || name == "")
        {
            errorMessage = "Name cannot be empty";
            return false;
        }

        if (existingNames.SingleOrDefault(n => string.Equals(n, name, StringComparison.CurrentCultureIgnoreCase)) != null)
        {
            errorMessage = "Name already exists";
            return false;
        }

        return true;
    }

    public static bool ValidateNameEdit(string name, List<string> existingNames, string selectedName, out string errorMessage)
    {
        errorMessage = "";
        if (name == null || name == "")
        {
            errorMessage = "Name cannot be empty";
            return false;
        }

        var existingName = existingNames.SingleOrDefault(n => string.Equals(n, name, StringComparison.CurrentCultureIgnoreCase));
        if (existingName != null && !string.Equals(existingName, selectedName, StringComparison.CurrentCultureIgnoreCase))
        {
            errorMessage = "Name already exists";
            return false;
        }

        return true;
    }
}
