using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Domain_lib
{
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlRoot("userlist", Namespace = "", IsNullable = false)]
    public class UserList
    {
        [XmlElement("org-user")]
        public List<Owner> Owners { get; set; } = [];
    }
}
