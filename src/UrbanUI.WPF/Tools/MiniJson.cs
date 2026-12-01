using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
namespace UrbanUI.WPF.Tools
{
   /// <summary>
   /// Small JSON reader for the theme and icon files. Objects become case-insensitive dictionaries, arrays become lists,
   /// numbers become doubles. Comments and trailing commas are accepted. Errors throw <see cref="FormatException"/>
   /// with the line and column.
   /// </summary>
   internal static class MiniJson
   {
      internal const int DefaultMaxDepth = 64;
      internal static object Parse(string json, int maxDepth = DefaultMaxDepth)
      {
         if (json == null)
         {
            throw new ArgumentNullException(nameof(json));
         }
         var reader = new Reader(json, maxDepth);
         reader.SkipTrivia();
         object value = reader.ReadValue(0);
         reader.SkipTrivia();
         if (!reader.AtEnd)
         {
            throw reader.Error("Unexpected content after the JSON value.");
         }
         return value;
      }
      internal static string GetString(IDictionary<string, object> source, string key)
      {
         if (!TryGet(source, key, out object value) || value == null)
         {
            return null;
         }
         if (value is string text)
         {
            return text;
         }
         if (value is double number)
         {
            return number.ToString("R", CultureInfo.InvariantCulture);
         }
         if (value is bool flag)
         {
            return flag ? "true" : "false";
         }
         throw new FormatException("Property '" + key + "' must be a string.");
      }
      internal static bool GetBool(IDictionary<string, object> source, string key)
      {
         if (!TryGet(source, key, out object value) || value == null)
         {
            return false;
         }
         if (value is bool flag)
         {
            return flag;
         }
         if (value is string text && bool.TryParse(text.Trim(), out bool parsed))
         {
            return parsed;
         }
         throw new FormatException("Property '" + key + "' must be true or false.");
      }
      internal static double GetDouble(IDictionary<string, object> source, string key)
      {
         if (!TryGet(source, key, out object value) || value == null)
         {
            return 0;
         }
         if (value is double number)
         {
            return number;
         }
         if (value is string text && double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed))
         {
            return parsed;
         }
         throw new FormatException("Property '" + key + "' must be a number.");
      }
      internal static List<object> GetList(IDictionary<string, object> source, string key)
      {
         if (!TryGet(source, key, out object value) || value == null)
         {
            return null;
         }
         if (value is List<object> list)
         {
            return list;
         }
         throw new FormatException("Property '" + key + "' must be an array.");
      }
      internal static Dictionary<string, object> GetObject(IDictionary<string, object> source, string key)
      {
         if (!TryGet(source, key, out object value) || value == null)
         {
            return null;
         }
         if (value is Dictionary<string, object> map)
         {
            return map;
         }
         throw new FormatException("Property '" + key + "' must be an object.");
      }
      internal static bool TryGet(IDictionary<string, object> source, string key, out object value)
      {
         value = null;
         return source != null && source.TryGetValue(key, out value);
      }
      private sealed class Reader
      {
         private readonly string _text;
         private readonly int _maxDepth;
         private int _pos;
         internal Reader(string text, int maxDepth)
         {
            _text = text;
            _maxDepth = maxDepth;
            if (_text.Length > 0 && _text[0] == '\uFEFF')
            {
               _pos = 1;
            }
         }
         internal bool AtEnd => _pos >= _text.Length;
         internal FormatException Error(string message)
         {
            int line = 1;
            int column = 1;
            int end = Math.Min(_pos, _text.Length);
            for (int i = 0; i < end; i++)
            {
               if (_text[i] == '\n')
               {
                  line++;
                  column = 1;
               }
               else
               {
                  column++;
               }
            }
            return new FormatException("Invalid JSON at line " + line + ", column " + column + ": " + message);
         }
         internal void SkipTrivia()
         {
            while (_pos < _text.Length)
            {
               char c = _text[_pos];
               if (char.IsWhiteSpace(c))
               {
                  _pos++;
               }
               else if (c == '/' && _pos + 1 < _text.Length && _text[_pos + 1] == '/')
               {
                  while (_pos < _text.Length && _text[_pos] != '\n')
                  {
                     _pos++;
                  }
               }
               else if (c == '/' && _pos + 1 < _text.Length && _text[_pos + 1] == '*')
               {
                  int close = _text.IndexOf("*/", _pos + 2, StringComparison.Ordinal);
                  if (close < 0)
                  {
                     _pos = _text.Length;
                     throw Error("Unterminated comment.");
                  }
                  _pos = close + 2;
               }
               else
               {
                  break;
               }
            }
         }
         internal object ReadValue(int depth)
         {
            if (_pos >= _text.Length)
            {
               throw Error("Unexpected end of input.");
            }
            char c = _text[_pos];
            switch (c)
            {
               case '{':
                  return ReadObject(depth + 1);
               case '[':
                  return ReadArray(depth + 1);
               case '"':
                  return ReadString();
               case 't':
                  ReadWord("true");
                  return true;
               case 'f':
                  ReadWord("false");
                  return false;
               case 'n':
                  ReadWord("null");
                  return null;
               default:
                  if (c == '-' || (c >= '0' && c <= '9'))
                  {
                     return ReadNumber();
                  }
                  throw Error("Unexpected character '" + c + "'.");
            }
         }
         private Dictionary<string, object> ReadObject(int depth)
         {
            if (depth > _maxDepth)
            {
               throw Error("Nesting is deeper than " + _maxDepth + " levels.");
            }
            _pos++;
            var map = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            while (true)
            {
               SkipTrivia();
               if (_pos >= _text.Length)
               {
                  throw Error("Unterminated object.");
               }
               if (_text[_pos] == '}')
               {
                  _pos++;
                  return map;
               }
               if (_text[_pos] != '"')
               {
                  throw Error("Expected a property name.");
               }
               string name = ReadString();
               SkipTrivia();
               if (_pos >= _text.Length || _text[_pos] != ':')
               {
                  throw Error("Expected ':' after the property name.");
               }
               _pos++;
               SkipTrivia();
               map[name] = ReadValue(depth);
               SkipTrivia();
               if (_pos < _text.Length && _text[_pos] == ',')
               {
                  _pos++;
               }
               else if (_pos >= _text.Length || _text[_pos] != '}')
               {
                  throw Error("Expected ',' or '}'.");
               }
            }
         }
         private List<object> ReadArray(int depth)
         {
            if (depth > _maxDepth)
            {
               throw Error("Nesting is deeper than " + _maxDepth + " levels.");
            }
            _pos++;
            var list = new List<object>();
            while (true)
            {
               SkipTrivia();
               if (_pos >= _text.Length)
               {
                  throw Error("Unterminated array.");
               }
               if (_text[_pos] == ']')
               {
                  _pos++;
                  return list;
               }
               list.Add(ReadValue(depth));
               SkipTrivia();
               if (_pos < _text.Length && _text[_pos] == ',')
               {
                  _pos++;
               }
               else if (_pos >= _text.Length || _text[_pos] != ']')
               {
                  throw Error("Expected ',' or ']'.");
               }
            }
         }
         private string ReadString()
         {
            _pos++;
            var sb = new StringBuilder();
            while (true)
            {
               if (_pos >= _text.Length)
               {
                  throw Error("Unterminated string.");
               }
               char c = _text[_pos++];
               if (c == '"')
               {
                  return sb.ToString();
               }
               if (c != '\\')
               {
                  sb.Append(c);
                  continue;
               }
               if (_pos >= _text.Length)
               {
                  throw Error("Unterminated string.");
               }
               char e = _text[_pos++];
               switch (e)
               {
                  case '"': sb.Append('"'); break;
                  case '\\': sb.Append('\\'); break;
                  case '/': sb.Append('/'); break;
                  case 'b': sb.Append('\b'); break;
                  case 'f': sb.Append('\f'); break;
                  case 'n': sb.Append('\n'); break;
                  case 'r': sb.Append('\r'); break;
                  case 't': sb.Append('\t'); break;
                  case 'u':
                     if (_pos + 4 > _text.Length || !int.TryParse(_text.Substring(_pos, 4), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int code))
                     {
                        throw Error("Invalid \\u escape.");
                     }
                     sb.Append((char)code);
                     _pos += 4;
                     break;
                  default:
                     _pos--;
                     throw Error("Invalid escape '\\" + e + "'.");
               }
            }
         }
         private double ReadNumber()
         {
            int start = _pos;
            while (_pos < _text.Length)
            {
               char c = _text[_pos];
               if ((c >= '0' && c <= '9') || c == '-' || c == '+' || c == '.' || c == 'e' || c == 'E')
               {
                  _pos++;
               }
               else
               {
                  break;
               }
            }
            if (!double.TryParse(_text.Substring(start, _pos - start), NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
            {
               _pos = start;
               throw Error("Invalid number.");
            }
            return number;
         }
         private void ReadWord(string word)
         {
            if (string.CompareOrdinal(_text, _pos, word, 0, word.Length) != 0)
            {
               throw Error("Unexpected token.");
            }
            _pos += word.Length;
         }
      }
   }
}