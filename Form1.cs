using System;
using System.Text;
using System.Windows.Forms;

namespace StringManipulationTool
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 1. FORM LOAD EVENT: Jab program shuru hoga to yeh automatic chalega
        private void Form1_Load(object sender, EventArgs e)
        {
            // ComboBox me pehla item (index 0) automatic select karne ke liye
            if (cmbOperations.Items.Count > 0)
            {
                cmbOperations.SelectedIndex = 0;
            }

            lblStatus.Text = "Status: Application Ready. Select an operation and click Execute.";
        }

        // 2. EXECUTE BUTTON CLICK EVENT: Button dabane par yeh chalega
        private void btnExecute_Click(object sender, EventArgs e)
        {
            // Edge Case Handling: Input validation (Null check)
            if (txtInput.Text == null)
            {
                MessageBox.Show("Input cannot be null.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string userInput = txtInput.Text;
            int selectedIndex = cmbOperations.SelectedIndex;

            // Edge Case: Agar koi item select nahi kiya gaya
            if (selectedIndex == -1)
            {
                lblStatus.Text = "Status: Please select an operation first.";
                return;
            }

            // RichTextBox ko clear karna aur status update karna
            rtbOutput.Clear();
            lblStatus.Text = $"Status: Executing operation {selectedIndex + 1}...";

            // StringBuilder ka istemal formatted output generate karne ke liye
            StringBuilder output = new StringBuilder();
            output.AppendLine("======================================================================");
            output.AppendLine($" OPERATION RESULT: {cmbOperations.SelectedItem}");
            output.AppendLine("======================================================================");
            output.AppendLine($"Original Input: \"{userInput}\"");
            output.AppendLine("----------------------------------------------------------------------\n");

            // 15 Operations ke liye Switch Case
            switch (selectedIndex)
            {
                case 0: // 1. Basic Declaration
                    string normalStr = "Hello";
                    string emptyStr = string.Empty;
                    string? nullStr = null;

                    output.AppendLine("[CODE EXAMPLES]");
                    output.AppendLine("string normalStr = \"Hello\";");
                    output.AppendLine("string emptyStr = string.Empty;");
                    output.AppendLine("string? nullStr = null;");
                    output.AppendLine("\n[EXPLANATION / RESULTS]");
                    output.AppendLine($"normalStr Length: {normalStr.Length}");
                    output.AppendLine($"emptyStr Length: {emptyStr.Length}");
                    output.AppendLine($"nullStr is null: {nullStr == null}");
                    break;

                case 1: // 2. Concatenation
                    string part1 = "Welcome";
                    string part2 = "To";
                    string part3 = ".NET 8";

                    string plusOp = part1 + " " + part2 + " " + part3;
                    string concatFn = string.Concat(part1, " ", part2, " ", part3);
                    string joinFn = string.Join(" - ", part1, part2, part3);

                    output.AppendLine("[RESULTS]");
                    output.AppendLine($"+ Operator : {plusOp}");
                    output.AppendLine($"Concat()    : {concatFn}");
                    output.AppendLine($"Join()      : {joinFn}");
                    output.AppendLine("\n[EXPLANATION]");
                    output.AppendLine("string.Join() takes a separator (' - ') as the first parameter to connect strings smoothly.");
                    break;

                case 2: // 3. Interpolation
                    int studentCount = 45;
                    DateTime currentDateTime = DateTime.Now;

                    // Modern C# Feature: $ syntax with expressions and formatting
                    string interpolated = $"Notification: {userInput} (Count: {studentCount}, Date: {currentDateTime:yyyy-MM-dd})";

                    output.AppendLine("[RESULT]");
                    output.AppendLine(interpolated);
                    output.AppendLine("\n[EXPLANATION]");
                    output.AppendLine("The '$' character allows embedding variables and expressions directly inside {} brackets without concatenation.");
                    break;

                case 3: // 4. Length & Empty Check
                    bool isNullOrEmpty = string.IsNullOrEmpty(userInput);
                    bool isNullOrWhiteSpace = string.IsNullOrWhiteSpace(userInput);

                    output.AppendLine("[RESULTS]");
                    output.AppendLine($"Total Length        : {userInput.Length} characters");
                    output.AppendLine($"IsNullOrEmpty()     : {isNullOrEmpty}");
                    output.AppendLine($"IsNullOrWhiteSpace(): {isNullOrWhiteSpace}");
                    output.AppendLine("\n[EXPLANATION]");
                    output.AppendLine("IsNullOrWhiteSpace returns true even if the string contains only spaces, tabs, or new lines.");
                    break;

                case 4: // 5. Comparison
                    string compareTarget = "HELLO .NET CORE 8 STUDENTS!";
                    bool caseSensitive = (userInput == compareTarget);
                    bool caseInsensitive = userInput.Equals(compareTarget, StringComparison.OrdinalIgnoreCase);

                    output.AppendLine($"Target String to Compare: \"{compareTarget}\"");
                    output.AppendLine("\n[RESULTS]");
                    output.AppendLine($"== Operator (Case-Sensitive)  : {caseSensitive}");
                    output.AppendLine($"Equals() (Case-Insensitive)   : {caseInsensitive}");
                    output.AppendLine("\n[EXPLANATION]");
                    output.AppendLine("StringComparison.OrdinalIgnoreCase safely compares strings by ignoring UPPER and lower case differences.");
                    break;

                case 5: // 6. Case Conversion
                    output.AppendLine("[RESULTS]");
                    output.AppendLine($"ToUpper(): {userInput.ToUpper()}");
                    output.AppendLine($"ToLower(): {userInput.ToLower()}");
                    output.AppendLine("\n[EXPLANATION]");
                    output.AppendLine("Converts all characters in the string to capital (UPPERCASE) or small (lowercase) letters.");
                    break;

                case 6: // 7. Substring
                    output.AppendLine("[RESULTS]");
                    // Safety checks to prevent index errors (Edge Case Handling)
                    if (userInput.Length >= 5)
                    {
                        output.AppendLine($"Substring(0, 5) [First 5 chars]: \"{userInput.Substring(0, 5)}\"");
                    }
                    if (userInput.Length >= 7)
                    {
                        output.AppendLine($"Substring(7)    [From index 7]  : \"{userInput.Substring(7)}\"");
                    }
                    else
                    {
                        output.AppendLine("Error: String length is too short to demonstrate full substring parameters.");
                    }
                    output.AppendLine("\n[EXPLANATION]");
                    output.AppendLine("Substring(startIndex, length) extracts a portion of the text starting from the specified index.");
                    break;

                case 7: // 8. Searching
                    bool containsDotNet = userInput.Contains(".NET");
                    bool startsWithHello = userInput.StartsWith("Hello");
                    bool endsWithExclamation = userInput.EndsWith("!");
                    int indexOfCore = userInput.IndexOf("Core");

                    output.AppendLine("[RESULTS]");
                    output.AppendLine($"Contains \".NET\"        : {containsDotNet}");
                    output.AppendLine($"StartsWith \"Hello\"    : {startsWithHello}");
                    output.AppendLine($"EndsWith \"!\"          : {endsWithExclamation}");
                    output.AppendLine($"IndexOf \"Core\"         : {indexOfCore} (Returns -1 if not found)");
                    output.AppendLine("\n[EXPLANATION]");
                    output.AppendLine("IndexOf returns the 0-based position index of the first occurrence of the specified word.");
                    break;

                case 8: // 9. Splitting
                    // Splitting string using space delimiter
                    string[] words = userInput.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    output.AppendLine("[RESULTS]");
                    output.AppendLine($"Total word tokens found: {words.Length}\n");
                    for (int i = 0; i < words.Length; i++)
                    {
                        output.AppendLine($"Word [{i}]: {words[i]}");
                    }
                    output.AppendLine("\n[EXPLANATION]");
                    output.AppendLine("StringSplitOptions.RemoveEmptyEntries cleans up redundant consecutive white spaces during the split process.");
                    break;

                case 9: // 10. Replacing
                    string replacedChars = userInput.Replace(' ', '_');
                    string replacedWords = userInput.Replace(".NET Core 8", "C# Advanced");

                    output.AppendLine("[RESULTS]");
                    output.AppendLine($"Character Replace (' ' to '_')      : {replacedChars}");
                    output.AppendLine($"String Replace (\".NET Core 8\")   : {replacedWords}");
                    output.AppendLine("\n[EXPLANATION]");
                    output.AppendLine("Replace() replaces all occurrences of a specific character or sub-string with a new one.");
                    break;

                case 10: // 11. Trimming
                    string messyString = "   " + userInput + "   \t";
                    output.AppendLine($"Messy Input Sample (With Spaces/Tabs): \"{messyString}\"");
                    output.AppendLine("\n[RESULTS]");
                    output.AppendLine($"Trim()      : \"{messyString.Trim()}\"");
                    output.AppendLine($"TrimStart() : \"{messyString.TrimStart()}\"");
                    output.AppendLine($"TrimEnd()   : \"{messyString.TrimEnd()}\"");
                    output.AppendLine("\n[EXPLANATION]");
                    output.AppendLine("Trim removes all leading and trailing whitespaces and tabs from the boundary edges.");
                    break;

                case 11: // 12. StringBuilder
                    StringBuilder sb = new StringBuilder("Initial Base Code: ");
                    sb.Append(userInput);
                    sb.Insert(0, "[LOG] ");
                    if (sb.Length > 25)
                    {
                        sb.Remove(25, sb.Length - 25); // Safe boundary removal
                        sb.Append("... (Truncated)");
                    }

                    output.AppendLine("[RESULT]");
                    output.AppendLine(sb.ToString());
                    output.AppendLine("\n[EXPLANATION]");
                    output.AppendLine("StringBuilder is mutable. It optimizes memory performance by not creating multiple overhead copies.");
                    break;

                case 12: // 13. Formatting
                    double amount = 1234.567;
                    int integerVal = 42;
                    double percentage = 0.752;

                    output.AppendLine("[RESULTS]");
                    output.AppendLine($"Currency Format (C)     : {amount.ToString("C")}");
                    output.AppendLine($"Fixed-Point Format (F2) : {amount.ToString("F2")}");
                    output.AppendLine($"Decimal Format (D4)     : {integerVal.ToString("D4")}");
                    output.AppendLine($"Percentage Format (P1)  : {percentage.ToString("P1")}");
                    output.AppendLine("\n[EXPLANATION]");
                    output.AppendLine("Format specifiers automatically format raw numeric data based on local system region configurations.");
                    break;

                case 13: // 14. Verbatim Strings
                    string windowsPath = @"C:\Program Files\Dotnet\sdk";
                    string multilineVerbatim = @"This is line 1
This is line 2
No need for escape characters like \n or \t.";

                    output.AppendLine("[RESULTS]");
                    output.AppendLine($"File Path Syntax: {windowsPath}");
                    output.AppendLine($"\nMultiline Text Content:\n{multilineVerbatim}");
                    output.AppendLine("\n[EXPLANATION]");
                    output.AppendLine("Verbatim string prefixed with '@' disables escape sequences so backslashes inside paths work natively.");
                    break;

                case 14: // 15. Raw String Literals
                    // Modern .NET 8 Feature using triple quotes """
                    string jsonString = """
                    {
                        "course": ".NET Core 8",
                        "status": "Active",
                        "nestedContent": {
                            "originalInput": "Text Data"
                        }
                    }
                    """;

                    output.AppendLine("[RESULT]");
                    output.AppendLine(jsonString);
                    output.AppendLine("\n[EXPLANATION]");
                    output.AppendLine("Introduced in modern C#. Raw string literals require at least three double quotes (\"\"\").");
                    output.AppendLine("They capture exactly how the text looks visually, preventing conflicts with brackets or internal quotes.");
                    break;

                default:
                    output.AppendLine("Unknown operation selected.");
                    break;
            }

            // Mukammal output ko RichTextBox me show karna
            rtbOutput.Text = output.ToString();
            lblStatus.Text = "Status: Execution completed successfully.";
        }
    }
}