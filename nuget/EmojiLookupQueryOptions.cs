using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.EmojiLookup
{
    /// <summary>
    /// Query options for the Emoji Lookup API
    /// </summary>
    public class EmojiLookupQueryOptions
    {
        /// <summary>
        /// The emoji for which you want to get the text representation (e.g., 🥳). A :shortcode: such as :smile: or a code point such as U+1F600 is also accepted
        /// </summary>
        [JsonProperty("emoji")]
        public string Emoji { get; set; }
    }
}
