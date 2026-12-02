using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace XUnity.AutoTranslator.Plugin.Core.Utilities
{
   /// <summary>
   /// Helpers that normalize Spanish translations toward neutral (Latin American / international) Spanish.
   /// </summary>
   internal static class NeutralSpanishHelper
   {
      private static readonly CultureInfo SpanishCulture = CultureInfo.GetCultureInfo( "es" );

      private static readonly HashSet<string> ExcludedSuffixWords = new HashSet<string>( StringComparer.OrdinalIgnoreCase )
      {
         "seis",
         "dieciséis",
         "veintiséis",
         "treintaiséis",
         "cuarentaiséis",
         "cincuentaiséis",
         "sesentaiséis",
         "setentaiséis",
         "ochentaiséis",
         "noventaiséis",
      };

      private static readonly HashSet<string> OsReflexiveVerbs = new HashSet<string>( StringComparer.OrdinalIgnoreCase )
      {
         "vais", "vayáis", "ibais", "fuisteis", "iréis", "iríais",
         "quedáis", "quedéis", "quedabais", "quedasteis",
         "sentáis", "sentéis", "sentabais", "sentasteis",
         "levantáis", "levantéis", "preparáis", "preparéis",
         "llamáis", "llaméis", "llamabais", "llamasteis",
         "sentís", "sintáis", "sentíais", "sentisteis",
         "ponéis", "pongáis", "poníais", "pusisteis",
         "divertís", "divirtáis", "calmáis", "calméis",
         "animáis", "animéis", "olvidáis", "olvidéis", "olvidasteis",
         "preocupáis", "preocupéis", "acordáis", "acordéis", "acordasteis",
         "equivocáis", "equivocasteis", "marcháis", "marchéis",
         "dais", "deis", "disteis",
         "habéis", "hayáis", "habíais",
         "estáis", "estéis", "estabais", "estuvisteis",
         "rendís", "rindáis", "escondéis", "escondáis",
         "movéis", "mováis", "acercáis", "acerquéis",
         "alejáis", "alejéis", "portáis", "portéis",
         "quejáis", "quejéis", "reís", "riáis",
         "dormís", "durmáis", "despertáis", "despertéis",
         "vestís", "vistáis", "ducháis", "duchéis",
         "laváis", "lavéis", "casáis", "caséis",
         "enamoráis", "enamoréis", "conocéis", "conozcáis",
         "veis", "veáis", "lleváis", "llevéis",
         "ayudáis", "ayudéis", "creéis", "creáis",
         "merecéis", "merezcáis", "atrevéis", "atreváis",
         "burláis", "burléis", "metéis", "metáis",
         "hacéis", "hagáis", "volvéis", "volváis",
      };

      private static readonly HashSet<string> OsDirectObjectVerbs = new HashSet<string>( StringComparer.OrdinalIgnoreCase )
      {
         "amo", "adoro", "quiero", "odio", "veo", "miro", "observo",
         "escucho", "oigo", "ayudo", "espero", "invito", "llamo",
         "busco", "encuentro", "conozco", "saludo", "entiendo",
         "comprendo", "recuerdo", "olvido", "llevo", "traigo",
         "dejo", "sigo", "detengo", "mato", "salvo", "protejo",
         "perdono", "felicito", "agradezco", "necesito", "extraño",
      };

      private static readonly Dictionary<string, string> WordReplacements = new Dictionary<string, string>( StringComparer.OrdinalIgnoreCase )
      {
         // Pronombres y posesivos de vosotros
         { "vosotros", "ustedes" },
         { "vosotras", "ustedes" },
         { "vuestro", "su" },
         { "vuestra", "su" },
         { "vuestros", "sus" },
         { "vuestras", "sus" },

         // Verbos irregulares, auxiliares y con cambio de raíz (vosotros -> ustedes)
         { "sois", "son" },
         { "erais", "eran" },
         { "fuisteis", "fueron" },
         { "seréis", "serán" },
         { "seríais", "serían" },
         { "seáis", "sean" },

         { "estáis", "están" },
         { "estabais", "estaban" },
         { "estuvisteis", "estuvieron" },
         { "estaréis", "estarán" },
         { "estaríais", "estarían" },
         { "estéis", "estén" },

         { "tenéis", "tienen" },
         { "teníais", "tenían" },
         { "tuvisteis", "tuvieron" },
         { "tendréis", "tendrán" },
         { "tendríais", "tendrían" },
         { "tengáis", "tengan" },

         { "habéis", "han" },
         { "habíais", "habían" },
         { "hubisteis", "hubieron" },
         { "habréis", "habrán" },
         { "habríais", "habrían" },
         { "hayáis", "hayan" },

         { "vais", "van" },
         { "ibais", "iban" },
         { "iréis", "irán" },
         { "iríais", "irían" },
         { "vayáis", "vayan" },

         { "venís", "vienen" },
         { "veníais", "venían" },
         { "vinisteis", "vinieron" },
         { "vendréis", "vendrán" },
         { "vendríais", "vendrían" },
         { "vengáis", "vengan" },

         { "podéis", "pueden" },
         { "podíais", "podían" },
         { "pudisteis", "pudieron" },
         { "podréis", "podrán" },
         { "podríais", "podrían" },
         { "podáis", "puedan" },

         { "queréis", "quieren" },
         { "queríais", "querían" },
         { "quisisteis", "quisieron" },
         { "querréis", "querrán" },
         { "querríais", "querrían" },
         { "queráis", "quieran" },

         { "sabéis", "saben" },
         { "sabíais", "sabían" },
         { "supisteis", "supieron" },
         { "sabréis", "sabrán" },
         { "sabríais", "sabrían" },
         { "sepáis", "sepan" },

         { "hacéis", "hacen" },
         { "hacíais", "hacían" },
         { "hicisteis", "hicieron" },
         { "haréis", "harán" },
         { "haríais", "harían" },
         { "hagáis", "hagan" },

         { "decís", "dicen" },
         { "decíais", "decían" },
         { "dijisteis", "dijeron" },
         { "diréis", "dirán" },
         { "diríais", "dirían" },
         { "digáis", "digan" },

         { "dais", "dan" },
         { "dabais", "daban" },
         { "disteis", "dieron" },
         { "daréis", "darán" },
         { "daríais", "darían" },
         { "deis", "den" },

         { "veis", "ven" },
         { "veíais", "veían" },
         { "visteis", "vieron" },
         { "veréis", "verán" },
         { "veríais", "verían" },
         { "veáis", "vean" },

         { "oís", "oyen" },
         { "oíais", "oían" },
         { "oísteis", "oyeron" },
         { "oiréis", "oirán" },
         { "oigáis", "oigan" },

         { "traéis", "traen" },
         { "trajisteis", "trajeron" },
         { "traeréis", "traerán" },
         { "traigáis", "traigan" },

         { "salís", "salen" },
         { "saldréis", "saldrán" },
         { "salgáis", "salgan" },

         { "ponéis", "ponen" },
         { "pusisteis", "pusieron" },
         { "pondréis", "pondrán" },
         { "pondríais", "pondrían" },
         { "pongáis", "pongan" },

         { "creéis", "creen" },
         { "creáis", "crean" },
         { "leéis", "leen" },
         { "leáis", "lean" },

         // Verbos con cambio vocálico o consonántico en presente/subjuntivo
         { "jugáis", "juegan" },
         { "juguéis", "jueguen" },
         { "pensáis", "piensan" },
         { "penséis", "piensen" },
         { "empezáis", "empiezan" },
         { "empecéis", "empiecen" },
         { "comenzáis", "comienzan" },
         { "comencéis", "comiencen" },
         { "contáis", "cuentan" },
         { "contéis", "cuenten" },
         { "mostráis", "muestran" },
         { "mostréis", "muestren" },
         { "encontráis", "encuentran" },
         { "encontréis", "encuentren" },
         { "recordáis", "recuerdan" },
         { "recordéis", "recuerden" },
         { "volvéis", "vuelven" },
         { "volváis", "vuelvan" },
         { "entendéis", "entienden" },
         { "entendáis", "entiendan" },
         { "sentís", "sienten" },
         { "sintáis", "sientan" },
         { "dormís", "duermen" },
         { "durmáis", "duerman" },
         { "morís", "mueren" },
         { "muráis", "mueran" },
         { "pedís", "piden" },
         { "pidáis", "pidan" },
         { "seguís", "siguen" },
         { "sigáis", "sigan" },
         { "conocéis", "conocen" },
         { "conozcáis", "conozcan" },
         { "parecéis", "parecen" },
         { "parezcáis", "parezcan" },
         { "merecéis", "merecen" },
         { "merezcáis", "merezcan" },
         { "sentáis", "sientan" },
         { "sentéis", "sienten" },
         { "acordáis", "acuerdan" },
         { "acordéis", "acuerden" },
         { "despertáis", "despiertan" },
         { "despertéis", "despierten" },
         { "vestís", "visten" },
         { "vistáis", "vistan" },
         { "reís", "ríen" },
         { "riáis", "rían" },
         { "mentís", "mienten" },
         { "mintáis", "mientan" },
         { "elegís", "eligen" },
         { "elijáis", "elijan" },
         { "cerráis", "cierran" },
         { "cerréis", "cierren" },
         { "perdeis", "pierden" },
         { "perdéis", "pierden" },
         { "perdáis", "pierdan" },
         { "movéis", "mueven" },
         { "mováis", "muevan" },
         { "probáis", "prueban" },
         { "probéis", "prueben" },
         { "cogéis", "toman" },
         { "cojáis", "tomen" },

         // Imperativos plurales de vosotros -> ustedes
         { "mirad", "miren" },
         { "venid", "vengan" },
         { "decid", "digan" },
         { "haced", "hagan" },
         { "tened", "tengan" },
         { "esperad", "esperen" },
         { "escuchad", "escuchen" },
         { "salid", "salgan" },
         { "tomad", "tomen" },
         { "coged", "tomen" },
         { "entrad", "entren" },
         { "callad", "callen" },
         { "callaos", "cállense" },
         { "sentaos", "siéntense" },
         { "levantaos", "levántense" },
         { "preparaos", "prepárense" },
         { "quedaos", "quédense" },
         { "idos", "váyanse" },
         { "animaos", "anímense" },
         { "calmaos", "cálmense" },
         { "moveos", "muévanse" },
         { "daos", "dense" },
         { "fijaos", "fíjense" },
         { "aseguraos", "asegúrense" },
         { "cuidaos", "cuídense" },
         { "olvidaos", "olvídense" },
         { "disculpad", "disculpen" },
         { "perdonad", "perdonen" },
         { "ayudad", "ayuden" },
         { "seguid", "sigan" },
         { "volved", "vuelvan" },
         { "traed", "traigan" },
         { "llevad", "lleven" },
         { "dejad", "dejen" },
         { "poned", "pongan" },
         { "abrid", "abran" },
         { "cerrad", "cierren" },
         { "guardad", "guarden" },
         { "buscad", "busquen" },
         { "elegid", "elijan" },
         { "recordad", "recuerden" },
         { "pensad", "piensen" },
         { "creed", "crean" },
         { "hablad", "hablen" },
         { "contad", "cuenten" },
         { "preguntad", "pregunten" },
         { "responded", "respondan" },
         { "aceptad", "acepten" },
         { "pulsad", "presionen" },
         { "presionad", "presionen" },
         { "tocad", "toquen" },
         { "dadme", "denme" },
         { "dadle", "denle" },
         { "dadles", "denles" },
         { "dadnos", "dennos" },
         { "decidme", "díganme" },
         { "decidle", "díganle" },
         { "decidles", "díganles" },
         { "decidnos", "dígannos" },
         { "hacedme", "háganme" },
         { "hacedlo", "háganlo" },
         { "hacedla", "háganla" },
         { "miradme", "mírenme" },
         { "miradlo", "mírenlo" },
         { "esperadme", "espérenme" },
         { "escuchadme", "escúchenme" },
         { "ayudadme", "ayúdenme" },
         { "seguidme", "síganme" },
         { "creedme", "créanme" },
         { "perdonadme", "perdónenme" },
         { "disculpadme", "discúlpenme" },

         // Léxico peninsular marcado -> español neutro
         { "ordenador", "computadora" },
         { "ordenadores", "computadoras" },
         { "coche", "auto" },
         { "coches", "autos" },
         { "gafas", "lentes" },
         { "zumo", "jugo" },
         { "zumos", "jugos" },
         { "patata", "papa" },
         { "patatas", "papas" },
         { "melocotón", "durazno" },
         { "melocotones", "duraznos" },
         { "cacahuete", "maní" },
         { "cacahuetes", "maníes" },
         { "jersey", "suéter" },
         { "jerséis", "suéteres" },
         { "enhorabuena", "felicidades" },
         { "aparcar", "estacionar" },
         { "aparca", "estaciona" },
         { "aparcan", "estacionan" },
         { "aparcado", "estacionado" },
         { "aparcamiento", "estacionamiento" },
         { "chaval", "chico" },
         { "chavala", "chica" },
         { "chavales", "chicos" },
         { "chavalas", "chicas" },
         { "ostras", "caramba" },
         { "jolín", "caramba" },
         { "jolines", "caramba" },

         // Verbo "coger" (cuando se usa con sentido peninsular de "tomar/agarrar")
         { "coger", "tomar" },
         { "cogerlo", "tomarlo" },
         { "cogerla", "tomarla" },
         { "cogerlos", "tomarlos" },
         { "cogerlas", "tomarlas" },
         { "cogerme", "tomarme" },
         { "cogerte", "tomarte" },
         { "cogerse", "tomarse" },
         { "cogernos", "tomarnos" },
         { "coges", "tomas" },
         { "coge", "toma" },
         { "cogemos", "tomamos" },
         { "cogen", "toman" },
         { "cogiendo", "tomando" },
         { "cogido", "tomado" },
         { "cogida", "tomada" },
         { "cogí", "tomé" },
         { "cogiste", "tomaste" },
         { "cogió", "tomó" },
         { "cogimos", "tomamos" },
         { "cogieron", "tomaron" },
         { "cogeré", "tomaré" },
         { "cogerás", "tomarás" },
         { "cogerá", "tomará" },
         { "cogeremos", "tomaremos" },
         { "cogerán", "tomarán" },
         { "cogería", "tomaría" },
         { "cogerías", "tomarías" },
         { "cogerían", "tomarían" },
         { "coja", "tome" },
         { "cojas", "tomes" },
         { "cojamos", "tomemos" },
         { "cojan", "tomen" },
      };

      private static readonly uint[] DictionaryLengthMask = new uint[ 256 ];

      static NeutralSpanishHelper()
      {
         foreach( var key in WordReplacements.Keys )
         {
            if( key.Length > 0 )
            {
               char c = ToLowerAsciiOrLatin1( key[ 0 ] );
               if( c < 256 )
               {
                  int bit = key.Length < 31 ? key.Length : 31;
                  DictionaryLengthMask[ c ] |= ( 1u << bit );
               }
            }
         }
      }

      /// <summary>
      /// Normalizes Spanish text toward neutral Spanish while preserving rich-text tags and template placeholders.
      /// </summary>
      public static string Normalize( string text )
      {
         if( string.IsNullOrEmpty( text ) )
         {
            return text;
         }

         StringBuilder sb = null;
         int lastCopied = 0;
         int len = text.Length;
         int i = 0;

         while( i < len )
         {
            char c = text[ i ];

            // Skip rich-text tags <...>
            if( c == '<' )
            {
               int close = FindRichTextTagEnd( text, i );
               if( close > 0 )
               {
                  i = close;
                  continue;
               }
               i++;
               continue;
            }

            // Skip template placeholders {{...}} or {0[:...]}
            if( c == '{' )
            {
               int close = FindTemplateEnd( text, i );
               if( close > 0 )
               {
                  i = close;
                  continue;
               }
               i++;
               continue;
            }

            if( !char.IsLetter( c ) )
            {
               i++;
               continue;
            }

            int wordStart = i;
            int wordEnd = i + 1;
            while( wordEnd < len && char.IsLetter( text[ wordEnd ] ) )
            {
               wordEnd++;
            }

            // Respect alphanumeric boundaries (?<![\p{L}\p{N}]) and (?![\p{L}\p{N}])
            if( ( wordStart > 0 && char.IsDigit( text[ wordStart - 1 ] ) )
               || ( wordEnd < len && char.IsDigit( text[ wordEnd ] ) ) )
            {
               i = wordEnd;
               continue;
            }

            int wordLen = wordEnd - wordStart;

            // 1. Article + vuestro/vuestra/vuestros/vuestras -> article + suyo/suya/suyos/suyas
            if( IsPossessiveArticle( text, wordStart, wordLen )
               && TryPeekNextWord( text, wordEnd, false, out int nextStart, out int nextEnd, out _ ) )
            {
               int nextLen = nextEnd - nextStart;
               if( TryGetArticlePossessiveReplacement( text, nextStart, nextLen, out string possRepl ) )
               {
                  AppendReplacement( ref sb, ref lastCopied, text, nextStart, nextEnd, nextStart, nextLen, possRepl );
                  i = nextEnd;
                  continue;
               }
            }

            // 2. Determiner + móvil/móviles -> determiner + celular/celulares
            if( IsMobileDeterminer( text, wordStart, wordLen )
               && TryPeekNextWord( text, wordEnd, false, out int mobStart, out int mobEnd, out _ ) )
            {
               int mobLen = mobEnd - mobStart;
               if( EqualsIgnoreCase( text, mobStart, mobLen, "móvil" ) )
               {
                  AppendReplacement( ref sb, ref lastCopied, text, mobStart, mobEnd, mobStart, mobLen, "celular" );
                  i = mobEnd;
                  continue;
               }
               if( EqualsIgnoreCase( text, mobStart, mobLen, "móviles" ) )
               {
                  AppendReplacement( ref sb, ref lastCopied, text, mobStart, mobEnd, mobStart, mobLen, "celulares" );
                  i = mobEnd;
                  continue;
               }
            }

            // 3. "id a por" / "(ir|vamos|...) a por"
            bool isId = wordLen == 2 && EqualsIgnoreCase( text, wordStart, 2, "id" );
            if( ( isId || IsAPorVerb( text, wordStart, wordLen ) )
               && TryPeekNextWord( text, wordEnd, false, out int aStart, out int aEnd, out _ )
               && ( aEnd - aStart ) == 1 && ( text[ aStart ] == 'a' || text[ aStart ] == 'A' )
               && TryPeekNextWord( text, aEnd, false, out int porStart, out int porEnd, out _ )
               && ( porEnd - porStart ) == 3 && EqualsIgnoreCase( text, porStart, 3, "por" ) )
            {
               if( isId )
               {
                  FlushPrefix( ref sb, ref lastCopied, text, wordStart );
                  AppendMatchedCase( sb, text, wordStart, wordLen, "vayan" );
                  sb.Append( " por" );
                  lastCopied = porEnd;
               }
               else
               {
                  FlushPrefix( ref sb, ref lastCopied, text, wordEnd );
                  sb.Append( " por" );
                  lastCopied = porEnd;
               }
               i = porEnd;
               continue;
            }

            // 4. Clitic "os" / "Os" (case-sensitive, never "OS")
            if( wordLen == 2 && ( text[ wordStart ] == 'o' || text[ wordStart ] == 'O' ) && text[ wordStart + 1 ] == 's' )
            {
               if( TryPeekNextWord( text, wordEnd, false, out int cliticNextStart, out int cliticNextEnd, out _ ) )
               {
                  int cliticNextLen = cliticNextEnd - cliticNextStart;
                  if( cliticNextLen >= 2 )
                  {
                     if( IsCliticPronoun( text, cliticNextStart, cliticNextLen ) )
                     {
                        AppendReplacement( ref sb, ref lastCopied, text, wordStart, wordEnd, wordStart, wordLen, "se" );
                        i = wordEnd;
                        continue;
                     }

                     if( IsLowerSpanishLetter( text[ cliticNextStart ] ) )
                     {
                        string nextWord = text.Substring( cliticNextStart, cliticNextLen );
                        string osRepl = OsReflexiveVerbs.Contains( nextWord )
                           ? "se"
                           : ( OsDirectObjectVerbs.Contains( nextWord ) ? "los" : "les" );
                        AppendReplacement( ref sb, ref lastCopied, text, wordStart, wordEnd, wordStart, wordLen, osRepl );
                        i = wordEnd;
                        continue;
                     }
                  }
               }
            }

            // 5. Interjection "vale"
            if( wordLen == 4 && EqualsIgnoreCase( text, wordStart, 4, "vale" ) )
            {
               if( TryHandleVale( ref sb, ref lastCopied, text, wordStart, wordEnd, out int nextPos ) )
               {
                  i = nextPos;
                  continue;
               }
            }

            // 6. Vocative "(oye|eh|hola|bueno|mira|vamos),? (tío|tía)"
            if( IsVocativeLead( text, wordStart, wordLen )
               && TryPeekNextWord( text, wordEnd, true, out int tioStart, out int tioEnd, out _ ) )
            {
               int tioLen = tioEnd - tioStart;
               if( tioLen == 3 && IsFollowedByPunctOrEnd( text, tioEnd, true, true ) )
               {
                  if( EqualsIgnoreCase( text, tioStart, 3, "tío" ) )
                  {
                     AppendReplacement( ref sb, ref lastCopied, text, tioStart, tioEnd, tioStart, tioLen, "amigo" );
                     i = tioEnd;
                     continue;
                  }
                  if( EqualsIgnoreCase( text, tioStart, 3, "tía" ) )
                  {
                     AppendReplacement( ref sb, ref lastCopied, text, tioStart, tioEnd, tioStart, tioLen, "amiga" );
                     i = tioEnd;
                     continue;
                  }
               }
            }

            // 7. Single-word dictionary or regular vosotros verb suffix
            bool mayDict = MayMatchDictionary( text, wordStart, wordLen );
            bool maySuffix = EndsWithVosotrosCandidate( text, wordStart, wordLen );
            if( mayDict || maySuffix )
            {
               string word = text.Substring( wordStart, wordLen );
               if( mayDict && WordReplacements.TryGetValue( word, out string direct ) )
               {
                  AppendReplacement( ref sb, ref lastCopied, text, wordStart, wordEnd, wordStart, wordLen, direct );
                  i = wordEnd;
                  continue;
               }

               if( maySuffix && TryNormalizeVosotrosVerbSuffix( word, out string conjugated ) )
               {
                  AppendReplacement( ref sb, ref lastCopied, text, wordStart, wordEnd, wordStart, wordLen, conjugated );
                  i = wordEnd;
                  continue;
               }
            }

            i = wordEnd;
         }

         if( sb == null )
         {
            return text;
         }

         if( lastCopied < len )
         {
            sb.Append( text, lastCopied, len - lastCopied );
         }

         return sb.ToString();
      }

      private static bool TryHandleVale( ref StringBuilder sb, ref int lastCopied, string text, int wordStart, int wordEnd, out int nextPos )
      {
         int len = text.Length;
         int wordLen = wordEnd - wordStart;

         // Check "¡\s*vale\s*!"
         int back = SkipWhitespaceBackward( text, wordStart - 1, lastCopied );
         if( back >= lastCopied && text[ back ] == '¡' )
         {
            int fwd = SkipWhitespaceForward( text, wordEnd );
            if( fwd < len && text[ fwd ] == '!' )
            {
               FlushPrefix( ref sb, ref lastCopied, text, back );
               sb.Append( '¡' );
               AppendMatchedCase( sb, text, wordStart, wordLen, "de acuerdo" );
               sb.Append( '!' );
               lastCopied = fwd + 1;
               nextPos = fwd + 1;
               return true;
            }
         }

         // Check "¿\s*vale\s*?"
         if( back >= lastCopied && text[ back ] == '¿' )
         {
            int fwd = SkipWhitespaceForward( text, wordEnd );
            if( fwd < len && text[ fwd ] == '?' )
            {
               FlushPrefix( ref sb, ref lastCopied, text, back );
               sb.Append( '¿' );
               AppendMatchedCase( sb, text, wordStart, wordLen, "de acuerdo" );
               sb.Append( '?' );
               lastCopied = fwd + 1;
               nextPos = fwd + 1;
               return true;
            }
         }

         // Check sentence start "(?:^|(?<=[.!?]\s+))vale(?=[,!.]|\s*$)"
         bool atSentenceStart = wordStart == 0;
         if( !atSentenceStart && wordStart >= 2 && char.IsWhiteSpace( text[ wordStart - 1 ] ) )
         {
            int p = SkipWhitespaceBackward( text, wordStart - 1, 0 );
            if( p >= 0 && ( text[ p ] == '.' || text[ p ] == '!' || text[ p ] == '?' ) )
            {
               atSentenceStart = true;
            }
         }

         if( atSentenceStart && IsFollowedByPunctOrEnd( text, wordEnd, true, false ) )
         {
            AppendReplacement( ref sb, ref lastCopied, text, wordStart, wordEnd, wordStart, wordLen, "está bien" );
            nextPos = wordEnd;
            return true;
         }

         // Check ",\s*vale(?=[.!?]|\s*$)"
         if( back >= lastCopied && text[ back ] == ',' && IsFollowedByPunctOrEnd( text, wordEnd, false, true ) )
         {
            FlushPrefix( ref sb, ref lastCopied, text, back );
            sb.Append( ", " );
            AppendMatchedCase( sb, text, wordStart, wordLen, "de acuerdo" );
            lastCopied = wordEnd;
            nextPos = wordEnd;
            return true;
         }

         nextPos = wordEnd;
         return false;
      }

      private static int FindRichTextTagEnd( string text, int start )
      {
         int len = text.Length;
         int j = start + 1;
         while( j < len )
         {
            char ch = text[ j ];
            if( ch == '<' )
            {
               return -1;
            }
            if( ch == '>' )
            {
               return j > start + 1 ? j + 1 : -1;
            }
            j++;
         }
         return -1;
      }

      private static int FindTemplateEnd( string text, int start )
      {
         int len = text.Length;
         if( start + 2 < len && text[ start + 1 ] == '{' )
         {
            int j = start + 2;
            while( j + 1 < len )
            {
               if( text[ j ] == '}' && text[ j + 1 ] == '}' )
               {
                  return j > start + 2 ? j + 2 : -1;
               }
               if( text[ j ] == '}' )
               {
                  return -1;
               }
               j++;
            }
            return -1;
         }

         if( start + 2 < len && text[ start + 1 ] >= '0' && text[ start + 1 ] <= '9' )
         {
            int j = start + 2;
            while( j < len && text[ j ] >= '0' && text[ j ] <= '9' )
            {
               j++;
            }
            if( j < len && text[ j ] == ':' )
            {
               j++;
               while( j < len && text[ j ] != '}' )
               {
                  j++;
               }
            }
            if( j < len && text[ j ] == '}' )
            {
               return j + 1;
            }
         }

         return -1;
      }

      private static bool TryPeekNextWord( string text, int from, bool allowComma, out int nextStart, out int nextEnd, out bool sawComma )
      {
         nextStart = 0;
         nextEnd = 0;
         sawComma = false;

         int len = text.Length;
         int pos = from;
         if( allowComma && pos < len && text[ pos ] == ',' )
         {
            sawComma = true;
            pos++;
         }

         int wsStart = pos;
         while( pos < len && char.IsWhiteSpace( text[ pos ] ) )
         {
            pos++;
         }

         if( pos == wsStart || pos >= len || !char.IsLetter( text[ pos ] ) )
         {
            return false;
         }

         nextStart = pos;
         pos++;
         while( pos < len && char.IsLetter( text[ pos ] ) )
         {
            pos++;
         }

         if( pos < len && char.IsDigit( text[ pos ] ) )
         {
            return false;
         }

         nextEnd = pos;
         return true;
      }

      private static bool IsFollowedByPunctOrEnd( string text, int pos, bool allowComma, bool allowQuestion )
      {
         int len = text.Length;
         if( pos >= len )
         {
            return true;
         }

         char c = text[ pos ];
         if( c == '!' || c == '.' || ( allowComma && c == ',' ) || ( allowQuestion && c == '?' ) )
         {
            return true;
         }

         while( pos < len )
         {
            if( !char.IsWhiteSpace( text[ pos ] ) )
            {
               return false;
            }
            pos++;
         }
         return true;
      }

      private static int SkipWhitespaceBackward( string text, int pos, int minIndex )
      {
         while( pos >= minIndex && char.IsWhiteSpace( text[ pos ] ) )
         {
            pos--;
         }
         return pos;
      }

      private static int SkipWhitespaceForward( string text, int pos )
      {
         int len = text.Length;
         while( pos < len && char.IsWhiteSpace( text[ pos ] ) )
         {
            pos++;
         }
         return pos;
      }

      private static bool MayMatchDictionary( string text, int start, int length )
      {
         char c = ToLowerAsciiOrLatin1( text[ start ] );
         if( c >= 256 )
         {
            return false;
         }

         int bit = length < 31 ? length : 31;
         return ( DictionaryLengthMask[ c ] & ( 1u << bit ) ) != 0;
      }

      private static bool EndsWithVosotrosCandidate( string text, int start, int length )
      {
         if( length < 5 )
         {
            return false;
         }

         char last = text[ start + length - 1 ];
         if( last != 's' && last != 'S' )
         {
            return false;
         }

         char prev = text[ start + length - 2 ];
         return prev == 'i' || prev == 'I' || prev == 'í' || prev == 'Í';
      }

      private static bool IsLowerSpanishLetter( char c )
      {
         return ( c >= 'a' && c <= 'z' )
            || c == 'á' || c == 'é' || c == 'í' || c == 'ó' || c == 'ú' || c == 'ü' || c == 'ñ';
      }

      private static bool IsPossessiveArticle( string text, int start, int len )
      {
         if( len == 2 )
         {
            return EqualsIgnoreCase( text, start, 2, "el" )
               || EqualsIgnoreCase( text, start, 2, "la" )
               || EqualsIgnoreCase( text, start, 2, "lo" );
         }
         if( len == 3 )
         {
            return EqualsIgnoreCase( text, start, 3, "los" )
               || EqualsIgnoreCase( text, start, 3, "las" );
         }
         return false;
      }

      private static bool TryGetArticlePossessiveReplacement( string text, int start, int len, out string replacement )
      {
         if( len == 7 )
         {
            if( EqualsIgnoreCase( text, start, 7, "vuestro" ) ) { replacement = "suyo"; return true; }
            if( EqualsIgnoreCase( text, start, 7, "vuestra" ) ) { replacement = "suya"; return true; }
         }
         else if( len == 8 )
         {
            if( EqualsIgnoreCase( text, start, 8, "vuestros" ) ) { replacement = "suyos"; return true; }
            if( EqualsIgnoreCase( text, start, 8, "vuestras" ) ) { replacement = "suyas"; return true; }
         }

         replacement = null;
         return false;
      }

      private static bool IsMobileDeterminer( string text, int start, int len )
      {
         switch( len )
         {
            case 2:
               return EqualsIgnoreCase( text, start, 2, "el" )
                  || EqualsIgnoreCase( text, start, 2, "la" )
                  || EqualsIgnoreCase( text, start, 2, "un" )
                  || EqualsIgnoreCase( text, start, 2, "mi" )
                  || EqualsIgnoreCase( text, start, 2, "tu" )
                  || EqualsIgnoreCase( text, start, 2, "su" );
            case 3:
               return EqualsIgnoreCase( text, start, 3, "los" )
                  || EqualsIgnoreCase( text, start, 3, "las" )
                  || EqualsIgnoreCase( text, start, 3, "una" )
                  || EqualsIgnoreCase( text, start, 3, "mis" )
                  || EqualsIgnoreCase( text, start, 3, "tus" )
                  || EqualsIgnoreCase( text, start, 3, "sus" )
                  || EqualsIgnoreCase( text, start, 3, "ese" );
            case 4:
               return EqualsIgnoreCase( text, start, 4, "unos" )
                  || EqualsIgnoreCase( text, start, 4, "unas" )
                  || EqualsIgnoreCase( text, start, 4, "este" );
            case 5:
               return EqualsIgnoreCase( text, start, 5, "aquel" );
            case 8:
               return EqualsIgnoreCase( text, start, 8, "teléfono" );
            case 9:
               return EqualsIgnoreCase( text, start, 9, "teléfonos" );
            default:
               return false;
         }
      }

      private static bool IsAPorVerb( string text, int start, int len )
      {
         switch( len )
         {
            case 2:
               return EqualsIgnoreCase( text, start, 2, "ir" )
                  || EqualsIgnoreCase( text, start, 2, "ve" )
                  || EqualsIgnoreCase( text, start, 2, "va" );
            case 3:
               return EqualsIgnoreCase( text, start, 3, "van" )
                  || EqualsIgnoreCase( text, start, 3, "ven" )
                  || EqualsIgnoreCase( text, start, 3, "iba" )
                  || EqualsIgnoreCase( text, start, 3, "voy" )
                  || EqualsIgnoreCase( text, start, 3, "vas" );
            case 4:
               return EqualsIgnoreCase( text, start, 4, "iban" );
            case 5:
               return EqualsIgnoreCase( text, start, 5, "vamos" )
                  || EqualsIgnoreCase( text, start, 5, "yendo" );
            case 6:
               return EqualsIgnoreCase( text, start, 6, "fuimos" )
                  || EqualsIgnoreCase( text, start, 6, "fueron" );
            default:
               return false;
         }
      }

      private static bool IsCliticPronoun( string text, int start, int len )
      {
         if( len == 2 )
         {
            return ( text[ start ] == 'l' || text[ start ] == 'L' )
               && ( text[ start + 1 ] == 'o' || text[ start + 1 ] == 'O'
                 || text[ start + 1 ] == 'a' || text[ start + 1 ] == 'A' );
         }
         if( len == 3 )
         {
            return ( text[ start ] == 'l' || text[ start ] == 'L' )
               && ( text[ start + 1 ] == 'o' || text[ start + 1 ] == 'O'
                 || text[ start + 1 ] == 'a' || text[ start + 1 ] == 'A' )
               && ( text[ start + 2 ] == 's' || text[ start + 2 ] == 'S' );
         }
         return false;
      }

      private static bool IsVocativeLead( string text, int start, int len )
      {
         switch( len )
         {
            case 2:
               return EqualsIgnoreCase( text, start, 2, "eh" );
            case 3:
               return EqualsIgnoreCase( text, start, 3, "oye" );
            case 4:
               return EqualsIgnoreCase( text, start, 4, "hola" )
                  || EqualsIgnoreCase( text, start, 4, "mira" );
            case 5:
               return EqualsIgnoreCase( text, start, 5, "bueno" )
                  || EqualsIgnoreCase( text, start, 5, "vamos" );
            default:
               return false;
         }
      }

      private static bool EqualsIgnoreCase( string text, int start, int len, string lowerLiteral )
      {
         if( len != lowerLiteral.Length )
         {
            return false;
         }

         for( int i = 0; i < len; i++ )
         {
            if( ToLowerAsciiOrLatin1( text[ start + i ] ) != lowerLiteral[ i ] )
            {
               return false;
            }
         }
         return true;
      }

      private static char ToLowerAsciiOrLatin1( char c )
      {
         if( c >= 'A' && c <= 'Z' )
         {
            return (char)( c + 32 );
         }
         if( c >= '\u00C0' && c <= '\u00DE' && c != '\u00D7' )
         {
            return (char)( c + 32 );
         }
         return c;
      }

      private static void FlushPrefix( ref StringBuilder sb, ref int lastCopied, string text, int copyUpTo )
      {
         if( sb == null )
         {
            sb = new StringBuilder( text.Length + 16 );
         }
         if( copyUpTo > lastCopied )
         {
            sb.Append( text, lastCopied, copyUpTo - lastCopied );
         }
      }

      private static void AppendReplacement(
         ref StringBuilder sb,
         ref int lastCopied,
         string text,
         int replaceStart,
         int replaceEnd,
         int caseStart,
         int caseLen,
         string target )
      {
         FlushPrefix( ref sb, ref lastCopied, text, replaceStart );
         AppendMatchedCase( sb, text, caseStart, caseLen, target );
         lastCopied = replaceEnd;
      }

      private static void AppendMatchedCase( StringBuilder sb, string source, int start, int len, string target )
      {
         if( len <= 0 || string.IsNullOrEmpty( target ) )
         {
            sb.Append( target );
            return;
         }

         bool hasLetter = false;
         bool allUpper = true;
         for( int i = 0; i < len; i++ )
         {
            char ch = source[ start + i ];
            if( char.IsLetter( ch ) )
            {
               hasLetter = true;
               if( !char.IsUpper( ch ) )
               {
                  allUpper = false;
                  break;
               }
            }
         }

         if( hasLetter && allUpper && len > 1 )
         {
            sb.Append( target.ToUpper( SpanishCulture ) );
            return;
         }

         if( char.IsUpper( source[ start ] ) )
         {
            sb.Append( char.ToUpper( target[ 0 ], SpanishCulture ) );
            if( target.Length > 1 )
            {
               sb.Append( target, 1, target.Length - 1 );
            }
            return;
         }

         sb.Append( target );
      }

      private static bool TryNormalizeVosotrosVerbSuffix( string word, out string normalized )
      {
         normalized = null;
         if( word.Length < 5 || ExcludedSuffixWords.Contains( word ) )
         {
            return false;
         }

         var lower = word.ToLower( SpanishCulture );

         if( lower.Length >= 8 && lower.EndsWith( "asteis", StringComparison.Ordinal ) )
         {
            normalized = lower.Substring( 0, lower.Length - 6 ) + "aron";
            return true;
         }

         if( lower.Length >= 8 && lower.EndsWith( "isteis", StringComparison.Ordinal ) )
         {
            normalized = lower.Substring( 0, lower.Length - 6 ) + "ieron";
            return true;
         }

         if( lower.Length >= 8 && ( lower.EndsWith( "aríais", StringComparison.Ordinal ) || lower.EndsWith( "eríais", StringComparison.Ordinal ) || lower.EndsWith( "iríais", StringComparison.Ordinal ) ) )
         {
            normalized = lower.Substring( 0, lower.Length - 1 ) + "n";
            return true;
         }

         if( lower.Length >= 7 && ( lower.EndsWith( "aréis", StringComparison.Ordinal ) || lower.EndsWith( "eréis", StringComparison.Ordinal ) || lower.EndsWith( "iréis", StringComparison.Ordinal ) ) )
         {
            normalized = lower.Substring( 0, lower.Length - 3 ) + "án";
            return true;
         }

         if( lower.Length >= 7 && lower.EndsWith( "abais", StringComparison.Ordinal ) )
         {
            normalized = lower.Substring( 0, lower.Length - 2 ) + "n";
            return true;
         }

         if( lower.Length >= 6 && lower.EndsWith( "íais", StringComparison.Ordinal ) )
         {
            normalized = lower.Substring( 0, lower.Length - 1 ) + "n";
            return true;
         }

         if( lower.Length >= 7 && ( lower.EndsWith( "areis", StringComparison.Ordinal ) || lower.EndsWith( "aseis", StringComparison.Ordinal ) || lower.EndsWith( "ereis", StringComparison.Ordinal ) || lower.EndsWith( "eseis", StringComparison.Ordinal ) || lower.EndsWith( "arais", StringComparison.Ordinal ) || lower.EndsWith( "ierais", StringComparison.Ordinal ) ) )
         {
            normalized = lower.Substring( 0, lower.Length - 2 ) + "n";
            return true;
         }

         if( lower.EndsWith( "áis", StringComparison.Ordinal ) )
         {
            normalized = lower.Substring( 0, lower.Length - 3 ) + "an";
            return true;
         }

         if( lower.EndsWith( "éis", StringComparison.Ordinal ) )
         {
            normalized = lower.Substring( 0, lower.Length - 3 ) + "en";
            return true;
         }

         return false;
      }
   }
}
