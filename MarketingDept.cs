using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab9
{
    public class MarketingDept : IMarketing
    {
        public Action<string> MessageGenerated;

        public string StartCampaign()
        {
            return "Маркетинг: Рекламну кампанію запущено";
        }

        public void MarketingDept_Event()
        {
            MessageGenerated?.Invoke(StartCampaign());
        }
    }
}
