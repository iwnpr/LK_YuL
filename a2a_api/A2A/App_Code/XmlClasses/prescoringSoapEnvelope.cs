namespace A2A.PrescoringXml
{
    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2003/05/soap-envelope")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://www.w3.org/2003/05/soap-envelope", IsNullable = false)]
    public partial class Envelope
    {

        private EnvelopeBody bodyField;

        /// <remarks/>
        public EnvelopeBody Body
        {
            get
            {
                return this.bodyField;
            }
            set
            {
                this.bodyField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://www.w3.org/2003/05/soap-envelope")]
    public partial class EnvelopeBody
    {

        private string loginField;

        private string passwordField;

        private string resourceIdField;

        private Request requestField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "ProcessingService")]
        public string Login
        {
            get
            {
                return this.loginField;
            }
            set
            {
                this.loginField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "ProcessingService")]
        public string Password
        {
            get
            {
                return this.passwordField;
            }
            set
            {
                this.passwordField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "ProcessingService")]
        public string ResourceId
        {
            get
            {
                return this.resourceIdField;
            }
            set
            {
                this.resourceIdField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "ProcessingService")]
        public Request Request
        {
            get
            {
                return this.requestField;
            }
            set
            {
                this.requestField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "ProcessingService")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "ProcessingService", IsNullable = false)]
    public partial class Request
    {

        private Request1 request1Field;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Request", Namespace = "")]
        public Request1 Request1
        {
            get
            {
                return this.request1Field;
            }
            set
            {
                this.request1Field = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute("Request", Namespace = "", IsNullable = false)]
    public partial class Request1
    {

        private string companyNameField;

        private string iNNField;

        private string regNumField;

        private string regPhoneField;

        private string reg_RegionField;

        private string reg_DistrictField;

        private string reg_DistrictExtField;

        private string reg_CityField;

        private string reg_CityExtField;

        private string reg_SettlementField;

        private string reg_SettlementExtField;

        private string reg_StreetField;

        private string reg_StreetExtField;

        private string reg_HouseField;

        private string reg_KorpusField;

        private string reg_StrField;

        private string reg_OfField;

        /// <remarks/>
        public string CompanyName
        {
            get
            {
                return this.companyNameField;
            }
            set
            {
                this.companyNameField = value;
            }
        }

        /// <remarks/>
        public string INN
        {
            get
            {
                return this.iNNField;
            }
            set
            {
                this.iNNField = value;
            }
        }

        /// <remarks/>
        public string RegNum
        {
            get
            {
                return this.regNumField;
            }
            set
            {
                this.regNumField = value;
            }
        }

        /// <remarks/>
        public string RegPhone
        {
            get
            {
                return this.regPhoneField;
            }
            set
            {
                this.regPhoneField = value;
            }
        }

        /// <remarks/>
        public string Reg_Region
        {
            get
            {
                return this.reg_RegionField;
            }
            set
            {
                this.reg_RegionField = value;
            }
        }

        /// <remarks/>
        public string Reg_District
        {
            get
            {
                return this.reg_DistrictField;
            }
            set
            {
                this.reg_DistrictField = value;
            }
        }

        /// <remarks/>
        public string Reg_DistrictExt
        {
            get
            {
                return this.reg_DistrictExtField;
            }
            set
            {
                this.reg_DistrictExtField = value;
            }
        }

        /// <remarks/>
        public string Reg_City
        {
            get
            {
                return this.reg_CityField;
            }
            set
            {
                this.reg_CityField = value;
            }
        }

        /// <remarks/>
        public string Reg_CityExt
        {
            get
            {
                return this.reg_CityExtField;
            }
            set
            {
                this.reg_CityExtField = value;
            }
        }

        /// <remarks/>
        public string Reg_Settlement
        {
            get
            {
                return this.reg_SettlementField;
            }
            set
            {
                this.reg_SettlementField = value;
            }
        }

        /// <remarks/>
        public string Reg_SettlementExt
        {
            get
            {
                return this.reg_SettlementExtField;
            }
            set
            {
                this.reg_SettlementExtField = value;
            }
        }

        /// <remarks/>
        public string Reg_Street
        {
            get
            {
                return this.reg_StreetField;
            }
            set
            {
                this.reg_StreetField = value;
            }
        }

        /// <remarks/>
        public string Reg_StreetExt
        {
            get
            {
                return this.reg_StreetExtField;
            }
            set
            {
                this.reg_StreetExtField = value;
            }
        }

        /// <remarks/>
        public string Reg_House
        {
            get
            {
                return this.reg_HouseField;
            }
            set
            {
                this.reg_HouseField = value;
            }
        }

        /// <remarks/>
        public string Reg_Korpus
        {
            get
            {
                return this.reg_KorpusField;
            }
            set
            {
                this.reg_KorpusField = value;
            }
        }

        /// <remarks/>
        public string Reg_Str
        {
            get
            {
                return this.reg_StrField;
            }
            set
            {
                this.reg_StrField = value;
            }
        }

        /// <remarks/>
        public string Reg_Of
        {
            get
            {
                return this.reg_OfField;
            }
            set
            {
                this.reg_OfField = value;
            }
        }
    }
}
