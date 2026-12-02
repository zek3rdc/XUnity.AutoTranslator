using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using XUnity.AutoTranslator.Plugin.Core.Shims;
using XUnity.Common.Utilities;

namespace XUnity.AutoTranslator.Plugin.Core.Utilities
{
   /// <summary>
   /// Helpers that ensures strings only contains standard ASCII characters.
   /// </summary>
   internal static class RomanizationHelper
   {
      public static string PostProcess( string text, TextPostProcessing postProcessing )
      {
         if( ( postProcessing & TextPostProcessing.ReplaceHtmlEntities ) != 0 )
         {
            text = WebUtility.HtmlDecode( text );
         }
         if( ( postProcessing & TextPostProcessing.ReplaceMacronWithCircumflex ) != 0 )
         {
            text = ConvertMacronToCircumflex( text );
         }
         if( ( postProcessing & TextPostProcessing.RemoveAllDiacritics ) != 0 )
         {
            text = DiacriticHelper.RemoveAllDiacritics( text );
         }
         if( ( postProcessing & TextPostProcessing.RemoveApostrophes ) != 0 )
         {
            text = RemoveNApostrophe( text );
         }
         if( ( postProcessing & TextPostProcessing.ReplaceWideCharacters ) != 0 )
         {
            text = ReplaceWideCharacters( text );
         }
         if( ( postProcessing & TextPostProcessing.NeutralSpanish ) != 0 )
         {
            text = NeutralSpanishHelper.Normalize( text );
         }
         return text;
      }

      public static string ReplaceWideCharacters( string input )
      {
         if( string.IsNullOrEmpty( input ) )
         {
            return input;
         }

         StringBuilder builder = null;
         var len = input.Length;

         for( int i = 0; i < len; i++ )
         {
            var c = input[ i ];
            if( c >= 0xFF00 && c <= 0xFF5E )
            {
               if( builder == null )
               {
                  builder = new StringBuilder( input );
               }
               builder[ i ] = (char)( c - 0xFEE0 );
            }
            else if( c == 0x3000 )
            {
               if( builder == null )
               {
                  builder = new StringBuilder( input );
               }
               builder[ i ] = (char)0x20;
            }
         }

         return builder != null ? builder.ToString() : input;
      }

      public static string ConvertMacronToCircumflex( string romanizedJapaneseText )
      {
         if( string.IsNullOrEmpty( romanizedJapaneseText ) )
         {
            return romanizedJapaneseText;
         }

         StringBuilder builder = null;
         int len = romanizedJapaneseText.Length;
         for( int i = 0; i < len; i++ )
         {
            var c = romanizedJapaneseText[ i ];
            char replacement;

            switch( c )
            {
               case 'Ā':
                  replacement = 'Â';
                  break;
               case 'ā':
                  replacement = 'â';
                  break;
               case 'Ī':
                  replacement = 'Î';
                  break;
               case 'ī':
                  replacement = 'î';
                  break;
               case 'Ū':
                  replacement = 'Û';
                  break;
               case 'ū':
                  replacement = 'û';
                  break;
               case 'Ē':
                  replacement = 'Ê';
                  break;
               case 'ē':
                  replacement = 'ê';
                  break;
               case 'Ō':
                  replacement = 'Ô';
                  break;
               case 'ō':
                  replacement = 'ô';
                  break;
               default:
                  if( builder != null )
                  {
                     builder.Append( c );
                  }
                  continue;
            }

            if( builder == null )
            {
               builder = new StringBuilder( len );
               if( i > 0 )
               {
                  builder.Append( romanizedJapaneseText, 0, i );
               }
            }
            builder.Append( replacement );
         }

         return builder != null ? builder.ToString() : romanizedJapaneseText;
      }

      public static string RemoveNApostrophe( string romanizedJapaneseText )
      {
         return romanizedJapaneseText
            .Replace( "n'", "n" )
            .Replace( "n’", "n" );
      }
   }
}
