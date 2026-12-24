using System.Reflection;
using App.Controllers;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace App
{
    /// <summary>
    /// Deixa no ar só a tela de avaliação e a área /Licenca do modelo (tela de aviso e sessão).
    /// Os controllers de exemplo do modelo continuam na pasta, sem rota.
    /// </summary>
    public class SomenteAvaliacao : IApplicationFeatureProvider<ControllerFeature>
    {
        public void PopulateFeature(IEnumerable<ApplicationPart> parts, ControllerFeature feature)
        {
            var avaliacao = typeof(AvaliacaoController).GetTypeInfo();
            var licenca = typeof(global::VendaERP.Core.Security.LicencaController).GetTypeInfo();
            foreach (var controller in feature.Controllers.Where(c => c != avaliacao && c != licenca).ToList())
            {
                feature.Controllers.Remove(controller);
            }
        }
    }
}
