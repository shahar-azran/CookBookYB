using System;
using System.ComponentModel.DataAnnotations;

namespace DTO_Library.Models.Attributes
{
    public class FirstLetterCapitalAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null)
            {
                return false;
            }
            string str = value as string;
            if (string.IsNullOrEmpty(str))
            {
                return false;
            }
            if (str[0] < 'A' || str[0] > 'Z')
            {
                return false;
            }
            for (int i = 1; i < str.Length; i++)
            {
                bool isLower = str[i] >= 'a' && str[i] <= 'z';
                bool isUpper = str[i] >= 'A' && str[i] <= 'Z';
                bool isSpace = str[i] == ' ';

                if (!isLower && !isUpper && !isSpace)
                {
                    return false;
                }
            }
            return true;
        }
    }
}