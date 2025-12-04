using System;
using System.Linq;

namespace CloudDragon.Web.Components.Pages
{
 /// <summary>
 /// Helper class for ManualCharacterCreator utility methods.
 /// </summary>
 public static class ManualCharacterCreatorHelper
 {
 public static string ToTitleCase(string input)
 {
 if (string.IsNullOrWhiteSpace(input)) return input;
 return string.Join(" ",
 input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
 .Select(word => char.ToUpper(word[0]) + word.Substring(1).ToLower()));
 }

 public static string CleanSubclassName(string raw)
 {
 if (string.IsNullOrWhiteSpace(raw)) return raw;
 var name = raw.StartsWith("subclass_", StringComparison.OrdinalIgnoreCase)
 ? raw.Substring("subclass_".Length)
 : raw;
 var parts = name.Split('_', StringSplitOptions.RemoveEmptyEntries);
 if (parts.Length ==0) return "";
 for (int i =0; i < parts.Length; i++)
 {
 parts[i] = char.ToUpper(parts[i][0]) + parts[i][1..].ToLower();
 }
 return string.Join(" ", parts);
 }

 public static string CleanDisplayName(string input)
 {
 if (string.IsNullOrWhiteSpace(input)) return input;
 return string.Join(" ",
 input.Replace("_", " ").Replace("(", "").Replace(")", "")
 .Split(' ', StringSplitOptions.RemoveEmptyEntries)
 .Select(word => char.ToUpper(word[0]) + word.Substring(1).ToLower()));
 }

 public static string CapitalizeFirst(string input)
 {
 if (string.IsNullOrWhiteSpace(input))
 return input;
 return char.ToUpper(input[0]) + input.Substring(1);
 }

 public static string ExtractSubclassName(string raw)
 {
 if (string.IsNullOrWhiteSpace(raw)) return raw;
 var name = raw.StartsWith("subclass_", StringComparison.OrdinalIgnoreCase)
 ? raw.Substring("subclass_".Length)
 : raw;
 var parts = name.Split('_', StringSplitOptions.RemoveEmptyEntries);
 if (parts.Length ==0) return "";
 var subclassName = parts.Last();
 return CleanDisplayName(subclassName);
 }
 }
}
