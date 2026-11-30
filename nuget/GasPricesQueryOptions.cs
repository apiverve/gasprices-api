using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.GasPrices
{
    /// <summary>
    /// Query options for the Gas Prices API
    /// </summary>
    public class GasPricesQueryOptions
    {
        /// <summary>
        /// Country to get prices for: US, GB (UK is accepted too), EU (the EU average) or any EU member code such as DE, FR or PL. English country names such as Germany are accepted too. Defaults to US. Countries other than US require a paid plan.
        /// </summary>
        [JsonProperty("country")]
        public string Country { get; set; }

        /// <summary>
        /// US only: any state as a code or full name (GA, Georgia), a region (eastcoast, newengland, centralatlantic, loweratlantic, midwest, gulfcoast, rockymountain, westcoast, westcoastexcalifornia) or a city (boston, chicago, cleveland, denver, houston, losangeles, miami, newyorkcity, sanfrancisco, seattle; spaces are fine). EIA publishes its own series for CA, CO, FL, MA, MN, NY, OH, TX and WA; any other state returns its PADD region average with resolvedFrom and a note. Omit for the national average. Requires a paid plan.
        /// </summary>
        [JsonProperty("area")]
        public string Area { get; set; }

        /// <summary>
        /// Currency to return prices in, as an ISO code (e.g. USD, EUR, GBP). Defaults to the country's own currency.
        /// </summary>
        [JsonProperty("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// Volume unit to price per: liter or gallon. Defaults to the source's unit (gallon for the US, liter elsewhere).
        /// </summary>
        [JsonProperty("unit")]
        public string Unit { get; set; }

        /// <summary>
        /// Date to look up (YYYY-MM-DD). Returns the survey week in effect on that date. Omit for the latest week.
        /// </summary>
        [JsonProperty("date")]
        public string Date { get; set; }
    }
}
