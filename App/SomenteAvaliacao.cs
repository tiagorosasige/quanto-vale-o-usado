using System.Reflection;
using App.Controllers;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace App
{
    /// <summary>
    /// Deixa no ar só a tela de avaliação. Os controllers de exemplo do modelo continuam na pasta, sem rota.
    /// </summary>
    public class SomenteAvaliacao : IApplicationFeatureProvider<ControllerFeature>
    {
        public void PopulateFeature(IEnumerable<ApplicationPart> parts, ControllerFeature feature)
        {
            var avaliacao = typeof(AvaliacaoController).GetTypeInfo();
            foreach (var controller in feature.Controllers.Where(c => c != avaliacao).ToList())
            {
                feature.Controllers.Remove(controller);
            }
        }
    }
}
