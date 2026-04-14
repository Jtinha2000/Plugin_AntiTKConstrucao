using Rocket.API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ZDG___AntiBarricadeTK
{
    public class Configuration : IRocketPluginConfiguration
    {
        [XmlArrayItem("WeaponID")]
        public List<ushort> WhitelistedWeapons { get; set; }
        public void LoadDefaults()
        {
            WhitelistedWeapons = new List<ushort> { 363 };
        }
    }
}
