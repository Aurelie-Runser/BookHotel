using System.Net.Http;
using System.Text;
using System.Collections.Generic;
using System.Xml.Linq;

namespace BookHotelApi.Utils
{
    public class SoapHelper
    {
        private readonly HttpClient _httpClient;

        public SoapHelper(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("AnalysesClient");
        }

        /**
        Génère le XML SOAP pour une opération donnée avec ses paramètres.
        temName = Nom de l'opération SOAP
        parameters = Paramètres de l'opération sous forme clé/valeur
        retourn le StringContent prêt à être envoyé via HttpClient
        **/
        public StringContent CreateSoapXml(string temName, IDictionary<string, object> parameters)
        {
            var sb = new StringBuilder();
            sb.AppendLine($@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">");
            sb.AppendLine("<soapenv:Header/>");
            sb.AppendLine("<soapenv:Body>");
            sb.AppendLine($@"<tem:{temName}>");

            foreach (var kvp in parameters)
            {
                sb.AppendLine($@"<tem:{kvp.Key}>{kvp.Value}</tem:{kvp.Key}>");
            }

            sb.AppendLine($@"</tem:{temName}>");
            sb.AppendLine("</soapenv:Body>");
            sb.AppendLine("</soapenv:Envelope>");

            var xmlContent = new StringContent(sb.ToString(), Encoding.UTF8, "text/xml");
            xmlContent.Headers.Add("SOAPAction", $"http://tempuri.org/IAnalysesService/{temName}");

            return xmlContent;
        }

        /**
        Effectue une requête SOAP et retourne le XDocument de réponse
        
        httpClient = HttpClient à utiliser
        temName = Nom de l'opération SOAP
        parameters = Paramètres de l'opération
        retourne le XDocument du SOAP response ou null si erreur
        **/
        public async Task<XDocument?> RequeteSOAP(string temName, IDictionary<string, object> parameters)
        {
            // Générer le XML
            var xmlContent = CreateSoapXml(temName, parameters);

            try
            {
                var response = await _httpClient.PostAsync("/AnalysesService.svc", xmlContent);

                var responseXml = await response.Content.ReadAsStringAsync();
                return XDocument.Parse(responseXml);
            }
            catch
            {
                // On peut log l'erreur ici si nécessaire
                return null;
            }

        }
    }

}