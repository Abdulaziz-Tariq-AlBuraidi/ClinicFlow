using System;
using System.ComponentModel.DataAnnotations;

namespace ClinicFlow.Helpers;

public class FutureDate : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is not DateTime dateValue)
            return true;

        if (dateValue < DateTime.Now)
            return false;

        return true;
    }
}