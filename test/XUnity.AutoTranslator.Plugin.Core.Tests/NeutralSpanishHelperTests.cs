using System.Diagnostics;
using Xunit;
using XUnity.AutoTranslator.Plugin.Core.Utilities;

namespace XUnity.AutoTranslator.Plugin.Core.Tests
{
   public class NeutralSpanishHelperTests
   {
      [Theory( DisplayName = "Neutralizes_Vosotros_And_Regional_Spanish" )]
      [InlineData( "Vosotros tenéis vuestro ordenador aquí.", "Ustedes tienen su computadora aquí." )]
      [InlineData( "VOSOTROS SOIS MIS AMIGOS.", "USTEDES SON MIS AMIGOS." )]
      [InlineData( "El vuestro está mejor que la vuestra.", "El suyo está mejor que la suya." )]
      [InlineData( "Os lo dije ayer, pero no me escuchasteis.", "Se lo dije ayer, pero no me escucharon." )]
      [InlineData( "¿Os vais ya o os quedáis un rato?", "¿Se van ya o se quedan un rato?" )]
      [InlineData( "Os quiero mucho, chicos.", "Los quiero mucho, chicos." )]
      [InlineData( "Os doy la bienvenida al servidor.", "Les doy la bienvenida al servidor." )]
      [InlineData( "Mirad hacia allá y coged vuestras cosas.", "Miren hacia allá y tomen sus cosas." )]
      [InlineData( "¡Callaos, idos de aquí!", "¡Cállense, váyanse de aquí!" )]
      [InlineData( "¡Vale! Vamos a por el coche.", "¡De acuerdo! Vamos por el auto." )]
      [InlineData( "Dejé mi móvil junto a las gafas y el zumo.", "Dejé mi celular junto a las lentes y el jugo." )]
      [InlineData( "Enhorabuena, habéis ganado las patatas y el melocotón.", "Felicidades, han ganado las papas y el durazno." )]
      [InlineData( "Si habláis muy rápido, no os entenderán.", "Si hablan muy rápido, no les entenderán." )]
      [InlineData( "Estabais cansados cuando llegasteis.", "Estaban cansados cuando llegaron." )]
      [InlineData( "Si tuvierais tiempo, vendríais también.", "Si tuvieran tiempo, vendrían también." )]
      [InlineData( "Id a por ellos.", "Vayan por ellos." )]
      [InlineData( "¡ Vale !", "¡De acuerdo!" )]
      [InlineData( "¿Vale?", "¿De acuerdo?" )]
      [InlineData( "Vale, empecemos.", "Está bien, empecemos." )]
      [InlineData( "Nos vemos mañana, vale.", "Nos vemos mañana, de acuerdo." )]
      [InlineData( "Oye, tía!", "Oye, amiga!" )]
      [InlineData( "Trae los teléfonos móviles.", "Trae los teléfonos celulares." )]
      public void Neutralizes_Vosotros_And_Regional_Spanish( string input, string expected )
      {
         var result = NeutralSpanishHelper.Normalize( input );

         Assert.Equal( expected, result );
      }

      [Theory( DisplayName = "Preserves_False_Positives_And_Markup" )]
      [InlineData( "Tengo dieciséis años y seis monedas.", "Tengo dieciséis años y seis monedas." )]
      [InlineData( "Windows OS requiere tu ID de usuario.", "Windows OS requiere tu ID de usuario." )]
      [InlineData( "Eso no vale la pena; tengo mucha sed.", "Eso no vale la pena; tengo mucha sed." )]
      [InlineData( "Mi tío compró un objetivo móvil.", "Mi tío compró un objetivo móvil." )]
      [InlineData( "<color=#ff0000>Vosotros</color> tenéis {{0}} <ordenador> y {0}.", "<color=#ff0000>Ustedes</color> tienen {{0}} <ordenador> y {0}." )]
      [InlineData( "<color=#fff>Os</color> dije", "<color=#fff>Os</color> dije" )]
      public void Preserves_False_Positives_And_Markup( string input, string expected )
      {
         var result = NeutralSpanishHelper.Normalize( input );

         Assert.Equal( expected, result );
      }

      [Theory( DisplayName = "Normalizes_Spanish_Language_Codes" )]
      [InlineData( "es", false, "es" )]
      [InlineData( "es-419", false, "es" )]
      [InlineData( "es-MX", false, "es" )]
      [InlineData( "es-LA", false, "es" )]
      [InlineData( "es-419", true, "es-419" )]
      [InlineData( "es-ES", true, "es-ES" )]
      [InlineData( "ja", false, "ja" )]
      public void Normalizes_Spanish_Language_Codes( string input, bool preferLatAm, string expected )
      {
         Assert.Equal( expected, LanguageHelper.NormalizeSpanishLanguageCode( input, preferLatAm ) );
      }

      [Theory( DisplayName = "Detects_Neutral_Spanish_Target" )]
      [InlineData( "es", true )]
      [InlineData( "es-419", true )]
      [InlineData( "es-MX", true )]
      [InlineData( "es-ES", false )]
      [InlineData( "en", false )]
      public void Detects_Neutral_Spanish_Target( string language, bool expected )
      {
         Assert.Equal( expected, LanguageHelper.IsNeutralSpanishTarget( language ) );
      }

      [Fact( DisplayName = "RomanizationHelper_PostProcess_Applies_NeutralSpanish" )]
      public void RomanizationHelper_PostProcess_Applies_NeutralSpanish()
      {
         var result = RomanizationHelper.PostProcess(
            "Vosotros &amp; vuestro coche",
            TextPostProcessing.ReplaceHtmlEntities | TextPostProcessing.NeutralSpanish );

         Assert.Equal( "Ustedes & su auto", result );
      }

      [Theory( DisplayName = "Normalize_Returns_Same_Instance_When_Unchanged" )]
      [InlineData( "Guardar partida" )]
      [InlineData( "<color=#00ff00>Nivel {0}</color> completado." )]
      [InlineData( "Windows OS requiere tu ID de usuario." )]
      [InlineData( "Tengo dieciséis años y seis monedas." )]
      [InlineData( "Mi tío compró {{0}} objetos ayer." )]
      public void Normalize_Returns_Same_Instance_When_Unchanged( string input )
      {
         var result = NeutralSpanishHelper.Normalize( input );

         Assert.Same( input, result );
      }

      [Theory( DisplayName = "RomanizationHelper_Returns_Same_Instance_When_Unchanged" )]
      [InlineData( "Hola mundo, ¿cómo están hoy?" )]
      [InlineData( "<color=#fff>Guardar partida</color>" )]
      public void RomanizationHelper_Returns_Same_Instance_When_Unchanged( string input )
      {
         Assert.Same( input, RomanizationHelper.ConvertMacronToCircumflex( input ) );
         Assert.Same( input, RomanizationHelper.ReplaceWideCharacters( input ) );
      }

      [Fact( DisplayName = "Normalize_Throughput_Is_Fast" )]
      public void Normalize_Throughput_Is_Fast()
      {
         var samples = new[]
         {
            "Guardar partida y salir del menú principal.",
            "Vosotros tenéis vuestro ordenador aquí.",
            "<color=#ff0000>¡Vale!</color> Os lo dije ayer, pero no me escuchasteis.",
            "Tengo dieciséis años y seis monedas de oro.",
            "Mirad hacia allá y coged vuestras cosas del coche.",
         };

         // Warmup
         for( int i = 0; i < samples.Length; i++ )
         {
            NeutralSpanishHelper.Normalize( samples[ i ] );
         }

         var sw = Stopwatch.StartNew();
         for( int i = 0; i < 10000; i++ )
         {
            NeutralSpanishHelper.Normalize( samples[ i % samples.Length ] );
         }
         sw.Stop();

         Assert.True( sw.ElapsedMilliseconds < 1000, $"Expected < 1000 ms for 10,000 normalizations, got {sw.ElapsedMilliseconds} ms." );
      }
   }
}
