namespace ExtensionValidation;

static class BracketValidation
{
    public static bool IsValidationBracket(this string input)
    {
        if (string.IsNullOrEmpty(input)) { return true; }

        char[] buffer = new char [input.Length];
        int ptr = 0;

        for (int i = 0; i < input.Length; i++)
        {
            char currentChar = input[i];

            if(currentChar == '(' || currentChar == '{' || currentChar == '[')
            {
                buffer[ptr++] = currentChar;
            }

            else if(currentChar == ')' || currentChar == '}' || currentChar == ']')
            {
                if(ptr == 0) { return false; }

                char last = buffer[ptr - 1];
                if((currentChar == ')' && last != '(') ||
                   (currentChar == '}' && last != '{') ||
                   (currentChar == '}' && last != '{')) 
                { return false; }

                ptr--;
            }
        }

        return ptr == 0;
    }
}
