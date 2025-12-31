using System;
using System.Collections;
using System.Data;
using System.Reflection;
using System.Runtime.Serialization;
using OutSystems.ObjectKeys;
using OutSystems.RuntimeCommon;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.HubEdition.RuntimePlatform.Db;
using OutSystems.Internal.Db;

namespace OutSystems.NssExternalDatabaseMySqlCleverClaude {

	public class ENPARAMETERSEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "9c1a7f9e-354b-44e7-850c-567e825a6197", "22f7276c-5952-4bb2-ba6e-d6ebcd57dec7", "PARAMETERS", "`information_schema`.`PARAMETERS`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`information_schema`.`PARAMETERS`"; 
					}
				} catch {
					return "`information_schema`.`PARAMETERS`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENPARAMETERSEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "specific_catalog", "SPECIFIC_CATALOG"
			}
			, { "specific_schema", "SPECIFIC_SCHEMA"
			}
			, { "specific_name", "SPECIFIC_NAME"
			}
			, { "ordinal_position", "ORDINAL_POSITION"
			}
			, { "parameter_mode", "PARAMETER_MODE"
			}
			, { "parameter_name", "PARAMETER_NAME"
			}
			, { "data_type", "DATA_TYPE"
			}
			, { "character_maximum_length", "CHARACTER_MAXIMUM_LENGTH"
			}
			, { "character_octet_length", "CHARACTER_OCTET_LENGTH"
			}
			, { "numeric_precision", "NUMERIC_PRECISION"
			}
			, { "numeric_scale", "NUMERIC_SCALE"
			}
			, { "datetime_precision", "DATETIME_PRECISION"
			}
			, { "character_set_name", "CHARACTER_SET_NAME"
			}
			, { "collation_name", "COLLATION_NAME"
			}
			, { "dtd_identifier", "DTD_IDENTIFIER"
			}
			, { "routine_type", "ROUTINE_TYPE"
			}
		};
		public static System.Collections.Generic.Dictionary<string, string> AttributesToDatabaseNamesMap() {
			return entityAttributes;
		}
		public static string AttributeDatabaseName(string attributeName) {
			string databaseName;
			entityAttributes.TryGetValue(attributeName, out databaseName);
			return databaseName;
		}
		public static string LocalViewName(int? tenant, string locale) {
			return ViewName(null, locale);
		}
		public static string ViewName(int? tenant, string locale) {
			return ENPARAMETERSEntityConfiguration.GetPhysicalTableName();
		}
	} // ENPARAMETERSEntity

	/// <summary>
	/// Entity <code>ENPARAMETERSEntityRecord</code> that represents the Service Studio entity
	///  <code>PARAMETERS</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("PARAMETERS", "bCf3IlJZsku6btbrzVfexw", "nn8anEs150SFDFZ+glphlw", 0, "`information_schema`.`PARAMETERS`", null)]
	[Serializable()]
	public partial struct ENPARAMETERSEntityRecord: ISerializable, ITypedRecord<ENPARAMETERSEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdSPECIFIC_CATALOG = GlobalObjectKey.Parse("nn8anEs150SFDFZ+glphlw*0fGtjYYMXkKAK_PlxcgYQQ");
		internal static readonly GlobalObjectKey IdSPECIFIC_SCHEMA = GlobalObjectKey.Parse("nn8anEs150SFDFZ+glphlw*vjNF59wveUyO3me4blSfjg");
		internal static readonly GlobalObjectKey IdSPECIFIC_NAME = GlobalObjectKey.Parse("nn8anEs150SFDFZ+glphlw*_TV6HefnW0usPE3hYC7pig");
		internal static readonly GlobalObjectKey IdORDINAL_POSITION = GlobalObjectKey.Parse("nn8anEs150SFDFZ+glphlw*3b5GozsIjEaSHb+UDaQu8g");
		internal static readonly GlobalObjectKey IdPARAMETER_MODE = GlobalObjectKey.Parse("nn8anEs150SFDFZ+glphlw*neqkOxkcBUiya1rCmXWO_Q");
		internal static readonly GlobalObjectKey IdPARAMETER_NAME = GlobalObjectKey.Parse("nn8anEs150SFDFZ+glphlw*TfmG1uKN9kK8b1hQ2fiWGg");
		internal static readonly GlobalObjectKey IdDATA_TYPE = GlobalObjectKey.Parse("nn8anEs150SFDFZ+glphlw*8qesaOTvpECbNKcJjg9nAw");
		internal static readonly GlobalObjectKey IdCHARACTER_MAXIMUM_LENGTH = GlobalObjectKey.Parse("nn8anEs150SFDFZ+glphlw*Dqcu5lXFcEqq1fAx70wfrg");
		internal static readonly GlobalObjectKey IdCHARACTER_OCTET_LENGTH = GlobalObjectKey.Parse("nn8anEs150SFDFZ+glphlw*089ms61iL0mpKkmSNIX05A");
		internal static readonly GlobalObjectKey IdNUMERIC_PRECISION = GlobalObjectKey.Parse("nn8anEs150SFDFZ+glphlw*MRQspcYuf0SdBu6IZimPaw");
		internal static readonly GlobalObjectKey IdNUMERIC_SCALE = GlobalObjectKey.Parse("nn8anEs150SFDFZ+glphlw*sdwZhhBGiUqJY26nsy0X+A");
		internal static readonly GlobalObjectKey IdDATETIME_PRECISION = GlobalObjectKey.Parse("nn8anEs150SFDFZ+glphlw*LOoMIQQrGEm+GZEuwXkG9g");
		internal static readonly GlobalObjectKey IdCHARACTER_SET_NAME = GlobalObjectKey.Parse("nn8anEs150SFDFZ+glphlw*5PFH6rg2bUOTuQJJg0D2SA");
		internal static readonly GlobalObjectKey IdCOLLATION_NAME = GlobalObjectKey.Parse("nn8anEs150SFDFZ+glphlw*sZeSEk3+1keEn3bI3igyOw");
		internal static readonly GlobalObjectKey IdDTD_IDENTIFIER = GlobalObjectKey.Parse("nn8anEs150SFDFZ+glphlw*aRFNSdqXEEi4XxCQ1tjtoQ");
		internal static readonly GlobalObjectKey IdROUTINE_TYPE = GlobalObjectKey.Parse("nn8anEs150SFDFZ+glphlw*VBmYJuV0nES535vfQm4zNQ");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("SPECIFIC_CATALOG", 64, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("SPECIFIC_CATALOG")]
		private string _ssSPECIFIC_CATALOG;
		public string ssSPECIFIC_CATALOG {
			get {
				return _ssSPECIFIC_CATALOG;
			}
			set {
				if ((_ssSPECIFIC_CATALOG!=value) || OptimizedAttributes[0]) {
					ChangedAttributes[0] = true;
					_ssSPECIFIC_CATALOG = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("SPECIFIC_SCHEMA", 64, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("SPECIFIC_SCHEMA")]
		private string _ssSPECIFIC_SCHEMA;
		public string ssSPECIFIC_SCHEMA {
			get {
				return _ssSPECIFIC_SCHEMA;
			}
			set {
				if ((_ssSPECIFIC_SCHEMA!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssSPECIFIC_SCHEMA = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("SPECIFIC_NAME", 64, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("SPECIFIC_NAME")]
		private string _ssSPECIFIC_NAME;
		public string ssSPECIFIC_NAME {
			get {
				return _ssSPECIFIC_NAME;
			}
			set {
				if ((_ssSPECIFIC_NAME!=value) || OptimizedAttributes[2]) {
					ChangedAttributes[2] = true;
					_ssSPECIFIC_NAME = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("ORDINAL_POSITION", 20, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("ORDINAL_POSITION")]
		private decimal _ssORDINAL_POSITION;
		public decimal ssORDINAL_POSITION {
			get {
				return _ssORDINAL_POSITION;
			}
			set {
				if ((_ssORDINAL_POSITION!=value) || OptimizedAttributes[3]) {
					ChangedAttributes[3] = true;
					_ssORDINAL_POSITION = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("PARAMETER_MODE", 5, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("PARAMETER_MODE")]
		private string _ssPARAMETER_MODE;
		public string ssPARAMETER_MODE {
			get {
				return _ssPARAMETER_MODE;
			}
			set {
				if ((_ssPARAMETER_MODE!=value) || OptimizedAttributes[4]) {
					ChangedAttributes[4] = true;
					_ssPARAMETER_MODE = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("PARAMETER_NAME", 64, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("PARAMETER_NAME")]
		private string _ssPARAMETER_NAME;
		public string ssPARAMETER_NAME {
			get {
				return _ssPARAMETER_NAME;
			}
			set {
				if ((_ssPARAMETER_NAME!=value) || OptimizedAttributes[5]) {
					ChangedAttributes[5] = true;
					_ssPARAMETER_NAME = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("DATA_TYPE", 2147483647, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("DATA_TYPE")]
		private string _ssDATA_TYPE;
		public string ssDATA_TYPE {
			get {
				return _ssDATA_TYPE;
			}
			set {
				if ((_ssDATA_TYPE!=value) || OptimizedAttributes[6]) {
					ChangedAttributes[6] = true;
					_ssDATA_TYPE = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("CHARACTER_MAXIMUM_LENGTH", 0, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("CHARACTER_MAXIMUM_LENGTH")]
		private long _ssCHARACTER_MAXIMUM_LENGTH;
		public long ssCHARACTER_MAXIMUM_LENGTH {
			get {
				return _ssCHARACTER_MAXIMUM_LENGTH;
			}
			set {
				if ((_ssCHARACTER_MAXIMUM_LENGTH!=value) || OptimizedAttributes[7]) {
					ChangedAttributes[7] = true;
					_ssCHARACTER_MAXIMUM_LENGTH = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("CHARACTER_OCTET_LENGTH", 0, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("CHARACTER_OCTET_LENGTH")]
		private long _ssCHARACTER_OCTET_LENGTH;
		public long ssCHARACTER_OCTET_LENGTH {
			get {
				return _ssCHARACTER_OCTET_LENGTH;
			}
			set {
				if ((_ssCHARACTER_OCTET_LENGTH!=value) || OptimizedAttributes[8]) {
					ChangedAttributes[8] = true;
					_ssCHARACTER_OCTET_LENGTH = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("NUMERIC_PRECISION", 0, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("NUMERIC_PRECISION")]
		private long _ssNUMERIC_PRECISION;
		public long ssNUMERIC_PRECISION {
			get {
				return _ssNUMERIC_PRECISION;
			}
			set {
				if ((_ssNUMERIC_PRECISION!=value) || OptimizedAttributes[9]) {
					ChangedAttributes[9] = true;
					_ssNUMERIC_PRECISION = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("NUMERIC_SCALE", 0, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("NUMERIC_SCALE")]
		private long _ssNUMERIC_SCALE;
		public long ssNUMERIC_SCALE {
			get {
				return _ssNUMERIC_SCALE;
			}
			set {
				if ((_ssNUMERIC_SCALE!=value) || OptimizedAttributes[10]) {
					ChangedAttributes[10] = true;
					_ssNUMERIC_SCALE = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("DATETIME_PRECISION", 0, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("DATETIME_PRECISION")]
		private long _ssDATETIME_PRECISION;
		public long ssDATETIME_PRECISION {
			get {
				return _ssDATETIME_PRECISION;
			}
			set {
				if ((_ssDATETIME_PRECISION!=value) || OptimizedAttributes[11]) {
					ChangedAttributes[11] = true;
					_ssDATETIME_PRECISION = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("CHARACTER_SET_NAME", 64, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("CHARACTER_SET_NAME")]
		private string _ssCHARACTER_SET_NAME;
		public string ssCHARACTER_SET_NAME {
			get {
				return _ssCHARACTER_SET_NAME;
			}
			set {
				if ((_ssCHARACTER_SET_NAME!=value) || OptimizedAttributes[12]) {
					ChangedAttributes[12] = true;
					_ssCHARACTER_SET_NAME = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("COLLATION_NAME", 64, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("COLLATION_NAME")]
		private string _ssCOLLATION_NAME;
		public string ssCOLLATION_NAME {
			get {
				return _ssCOLLATION_NAME;
			}
			set {
				if ((_ssCOLLATION_NAME!=value) || OptimizedAttributes[13]) {
					ChangedAttributes[13] = true;
					_ssCOLLATION_NAME = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("DTD_IDENTIFIER", 16777215, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("DTD_IDENTIFIER")]
		private string _ssDTD_IDENTIFIER;
		public string ssDTD_IDENTIFIER {
			get {
				return _ssDTD_IDENTIFIER;
			}
			set {
				if ((_ssDTD_IDENTIFIER!=value) || OptimizedAttributes[14]) {
					ChangedAttributes[14] = true;
					_ssDTD_IDENTIFIER = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("ROUTINE_TYPE", 9, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("ROUTINE_TYPE")]
		private string _ssROUTINE_TYPE;
		public string ssROUTINE_TYPE {
			get {
				return _ssROUTINE_TYPE;
			}
			set {
				if ((_ssROUTINE_TYPE!=value) || OptimizedAttributes[15]) {
					ChangedAttributes[15] = true;
					_ssROUTINE_TYPE = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENPARAMETERSEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(16, true);
			OptimizedAttributes = new BitArray(16, false);
			_ssSPECIFIC_CATALOG = "";
			_ssSPECIFIC_SCHEMA = "";
			_ssSPECIFIC_NAME = "";
			_ssORDINAL_POSITION = 0.0M;
			_ssPARAMETER_MODE = "";
			_ssPARAMETER_NAME = "";
			_ssDATA_TYPE = "";
			_ssCHARACTER_MAXIMUM_LENGTH = 0L;
			_ssCHARACTER_OCTET_LENGTH = 0L;
			_ssNUMERIC_PRECISION = 0L;
			_ssNUMERIC_SCALE = 0L;
			_ssDATETIME_PRECISION = 0L;
			_ssCHARACTER_SET_NAME = "";
			_ssCOLLATION_NAME = "";
			_ssDTD_IDENTIFIER = "";
			_ssROUTINE_TYPE = "";
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[0];
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
				}
			}
			get {
				BitArray[] all = new BitArray[0];
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSPECIFIC_CATALOG = r.ReadText(index++, "PARAMETERS.SPECIFIC_CATALOG", "");
			ssSPECIFIC_SCHEMA = r.ReadText(index++, "PARAMETERS.SPECIFIC_SCHEMA", "");
			ssSPECIFIC_NAME = r.ReadText(index++, "PARAMETERS.SPECIFIC_NAME", "");
			ssORDINAL_POSITION = r.ReadDecimal(index++, "PARAMETERS.ORDINAL_POSITION", 0.0M);
			ssPARAMETER_MODE = r.ReadText(index++, "PARAMETERS.PARAMETER_MODE", "");
			ssPARAMETER_NAME = r.ReadText(index++, "PARAMETERS.PARAMETER_NAME", "");
			ssDATA_TYPE = r.ReadText(index++, "PARAMETERS.DATA_TYPE", "");
			ssCHARACTER_MAXIMUM_LENGTH = r.ReadLongInteger(index++, "PARAMETERS.CHARACTER_MAXIMUM_LENGTH", 0L);
			ssCHARACTER_OCTET_LENGTH = r.ReadLongInteger(index++, "PARAMETERS.CHARACTER_OCTET_LENGTH", 0L);
			ssNUMERIC_PRECISION = r.ReadLongInteger(index++, "PARAMETERS.NUMERIC_PRECISION", 0L);
			ssNUMERIC_SCALE = r.ReadLongInteger(index++, "PARAMETERS.NUMERIC_SCALE", 0L);
			ssDATETIME_PRECISION = r.ReadLongInteger(index++, "PARAMETERS.DATETIME_PRECISION", 0L);
			ssCHARACTER_SET_NAME = r.ReadText(index++, "PARAMETERS.CHARACTER_SET_NAME", "");
			ssCOLLATION_NAME = r.ReadText(index++, "PARAMETERS.COLLATION_NAME", "");
			ssDTD_IDENTIFIER = r.ReadText(index++, "PARAMETERS.DTD_IDENTIFIER", "");
			ssROUTINE_TYPE = r.ReadText(index++, "PARAMETERS.ROUTINE_TYPE", "");
			ChangedAttributes = new BitArray(16, false);
			OptimizedAttributes = new BitArray(16, false);
		}
		/// <summary>
		/// Read from database
		/// </summary>
		/// <param name="r"> Data reader</param>
		public void ReadDB(IDataReader r) {
			int index = 0;
			Read(r, ref index);
		}

		/// <summary>
		/// Read from record
		/// </summary>
		/// <param name="r"> Record</param>
		public void ReadIM(ENPARAMETERSEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENPARAMETERSEntityRecord a, ENPARAMETERSEntityRecord b) {
			if (a.ssSPECIFIC_CATALOG != b.ssSPECIFIC_CATALOG) return false;
			if (a.ssSPECIFIC_SCHEMA != b.ssSPECIFIC_SCHEMA) return false;
			if (a.ssSPECIFIC_NAME != b.ssSPECIFIC_NAME) return false;
			if (a.ssORDINAL_POSITION != b.ssORDINAL_POSITION) return false;
			if (a.ssPARAMETER_MODE != b.ssPARAMETER_MODE) return false;
			if (a.ssPARAMETER_NAME != b.ssPARAMETER_NAME) return false;
			if (a.ssDATA_TYPE != b.ssDATA_TYPE) return false;
			if (a.ssCHARACTER_MAXIMUM_LENGTH != b.ssCHARACTER_MAXIMUM_LENGTH) return false;
			if (a.ssCHARACTER_OCTET_LENGTH != b.ssCHARACTER_OCTET_LENGTH) return false;
			if (a.ssNUMERIC_PRECISION != b.ssNUMERIC_PRECISION) return false;
			if (a.ssNUMERIC_SCALE != b.ssNUMERIC_SCALE) return false;
			if (a.ssDATETIME_PRECISION != b.ssDATETIME_PRECISION) return false;
			if (a.ssCHARACTER_SET_NAME != b.ssCHARACTER_SET_NAME) return false;
			if (a.ssCOLLATION_NAME != b.ssCOLLATION_NAME) return false;
			if (a.ssDTD_IDENTIFIER != b.ssDTD_IDENTIFIER) return false;
			if (a.ssROUTINE_TYPE != b.ssROUTINE_TYPE) return false;
			return true;
		}

		public static bool operator != (ENPARAMETERSEntityRecord a, ENPARAMETERSEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENPARAMETERSEntityRecord)) return false;
			return (this == (ENPARAMETERSEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSPECIFIC_CATALOG.GetHashCode()
				^ ssSPECIFIC_SCHEMA.GetHashCode()
				^ ssSPECIFIC_NAME.GetHashCode()
				^ ssORDINAL_POSITION.GetHashCode()
				^ ssPARAMETER_MODE.GetHashCode()
				^ ssPARAMETER_NAME.GetHashCode()
				^ ssDATA_TYPE.GetHashCode()
				^ ssCHARACTER_MAXIMUM_LENGTH.GetHashCode()
				^ ssCHARACTER_OCTET_LENGTH.GetHashCode()
				^ ssNUMERIC_PRECISION.GetHashCode()
				^ ssNUMERIC_SCALE.GetHashCode()
				^ ssDATETIME_PRECISION.GetHashCode()
				^ ssCHARACTER_SET_NAME.GetHashCode()
				^ ssCOLLATION_NAME.GetHashCode()
				^ ssDTD_IDENTIFIER.GetHashCode()
				^ ssROUTINE_TYPE.GetHashCode()
				;
			} catch {
				return base.GetHashCode();
			}
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context) {
			Type objInfo = this.GetType();
			FieldInfo[] fields;
			fields = objInfo.GetFields(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			for (int i = 0; i < fields.Length; i++)
			if (fields[i] .FieldType.IsSerializable)
			info.AddValue(fields[i] .Name, fields[i] .GetValue(this));
		}

		public ENPARAMETERSEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(16, true);
			OptimizedAttributes = new BitArray(16, false);
			_ssSPECIFIC_CATALOG = "";
			_ssSPECIFIC_SCHEMA = "";
			_ssSPECIFIC_NAME = "";
			_ssORDINAL_POSITION = 0.0M;
			_ssPARAMETER_MODE = "";
			_ssPARAMETER_NAME = "";
			_ssDATA_TYPE = "";
			_ssCHARACTER_MAXIMUM_LENGTH = 0L;
			_ssCHARACTER_OCTET_LENGTH = 0L;
			_ssNUMERIC_PRECISION = 0L;
			_ssNUMERIC_SCALE = 0L;
			_ssDATETIME_PRECISION = 0L;
			_ssCHARACTER_SET_NAME = "";
			_ssCOLLATION_NAME = "";
			_ssDTD_IDENTIFIER = "";
			_ssROUTINE_TYPE = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssSPECIFIC_CATALOG", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssSPECIFIC_CATALOG' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssSPECIFIC_CATALOG = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssSPECIFIC_SCHEMA", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssSPECIFIC_SCHEMA' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssSPECIFIC_SCHEMA = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssSPECIFIC_NAME", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssSPECIFIC_NAME' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssSPECIFIC_NAME = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssORDINAL_POSITION", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssORDINAL_POSITION' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssORDINAL_POSITION = (decimal) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssPARAMETER_MODE", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssPARAMETER_MODE' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssPARAMETER_MODE = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssPARAMETER_NAME", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssPARAMETER_NAME' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssPARAMETER_NAME = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssDATA_TYPE", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssDATA_TYPE' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssDATA_TYPE = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssCHARACTER_MAXIMUM_LENGTH", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssCHARACTER_MAXIMUM_LENGTH' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssCHARACTER_MAXIMUM_LENGTH = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssCHARACTER_OCTET_LENGTH", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssCHARACTER_OCTET_LENGTH' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssCHARACTER_OCTET_LENGTH = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssNUMERIC_PRECISION", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssNUMERIC_PRECISION' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssNUMERIC_PRECISION = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssNUMERIC_SCALE", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssNUMERIC_SCALE' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssNUMERIC_SCALE = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssDATETIME_PRECISION", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssDATETIME_PRECISION' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssDATETIME_PRECISION = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssCHARACTER_SET_NAME", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssCHARACTER_SET_NAME' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssCHARACTER_SET_NAME = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssCOLLATION_NAME", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssCOLLATION_NAME' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssCOLLATION_NAME = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssDTD_IDENTIFIER", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssDTD_IDENTIFIER' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssDTD_IDENTIFIER = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssROUTINE_TYPE", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssROUTINE_TYPE' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssROUTINE_TYPE = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENPARAMETERSEntityRecord Duplicate() {
			ENPARAMETERSEntityRecord t;
			t._ssSPECIFIC_CATALOG = this._ssSPECIFIC_CATALOG;
			t._ssSPECIFIC_SCHEMA = this._ssSPECIFIC_SCHEMA;
			t._ssSPECIFIC_NAME = this._ssSPECIFIC_NAME;
			t._ssORDINAL_POSITION = this._ssORDINAL_POSITION;
			t._ssPARAMETER_MODE = this._ssPARAMETER_MODE;
			t._ssPARAMETER_NAME = this._ssPARAMETER_NAME;
			t._ssDATA_TYPE = this._ssDATA_TYPE;
			t._ssCHARACTER_MAXIMUM_LENGTH = this._ssCHARACTER_MAXIMUM_LENGTH;
			t._ssCHARACTER_OCTET_LENGTH = this._ssCHARACTER_OCTET_LENGTH;
			t._ssNUMERIC_PRECISION = this._ssNUMERIC_PRECISION;
			t._ssNUMERIC_SCALE = this._ssNUMERIC_SCALE;
			t._ssDATETIME_PRECISION = this._ssDATETIME_PRECISION;
			t._ssCHARACTER_SET_NAME = this._ssCHARACTER_SET_NAME;
			t._ssCOLLATION_NAME = this._ssCOLLATION_NAME;
			t._ssDTD_IDENTIFIER = this._ssDTD_IDENTIFIER;
			t._ssROUTINE_TYPE = this._ssROUTINE_TYPE;
			t.ChangedAttributes = new BitArray(16);
			t.OptimizedAttributes = new BitArray(16);
			for (int i = 0; i < 16; i++) {
				t.ChangedAttributes[i] = ChangedAttributes[i];
				t.OptimizedAttributes[i] = OptimizedAttributes[i];
			}
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Entity");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".SPECIFIC_CATALOG")) VarValue.AppendAttribute(recordElem, "SPECIFIC_CATALOG", ssSPECIFIC_CATALOG, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "SPECIFIC_CATALOG");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".SPECIFIC_SCHEMA")) VarValue.AppendAttribute(recordElem, "SPECIFIC_SCHEMA", ssSPECIFIC_SCHEMA, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "SPECIFIC_SCHEMA");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".SPECIFIC_NAME")) VarValue.AppendAttribute(recordElem, "SPECIFIC_NAME", ssSPECIFIC_NAME, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "SPECIFIC_NAME");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".ORDINAL_POSITION")) VarValue.AppendAttribute(recordElem, "ORDINAL_POSITION", ssORDINAL_POSITION, detailLevel, TypeKind.Decimal); else VarValue.AppendOptimizedAttribute(recordElem, "ORDINAL_POSITION");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".PARAMETER_MODE")) VarValue.AppendAttribute(recordElem, "PARAMETER_MODE", ssPARAMETER_MODE, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "PARAMETER_MODE");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".PARAMETER_NAME")) VarValue.AppendAttribute(recordElem, "PARAMETER_NAME", ssPARAMETER_NAME, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "PARAMETER_NAME");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".DATA_TYPE")) VarValue.AppendAttribute(recordElem, "DATA_TYPE", ssDATA_TYPE, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "DATA_TYPE");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".CHARACTER_MAXIMUM_LENGTH")) VarValue.AppendAttribute(recordElem, "CHARACTER_MAXIMUM_LENGTH", ssCHARACTER_MAXIMUM_LENGTH, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "CHARACTER_MAXIMUM_LENGTH");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".CHARACTER_OCTET_LENGTH")) VarValue.AppendAttribute(recordElem, "CHARACTER_OCTET_LENGTH", ssCHARACTER_OCTET_LENGTH, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "CHARACTER_OCTET_LENGTH");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".NUMERIC_PRECISION")) VarValue.AppendAttribute(recordElem, "NUMERIC_PRECISION", ssNUMERIC_PRECISION, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "NUMERIC_PRECISION");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".NUMERIC_SCALE")) VarValue.AppendAttribute(recordElem, "NUMERIC_SCALE", ssNUMERIC_SCALE, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "NUMERIC_SCALE");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".DATETIME_PRECISION")) VarValue.AppendAttribute(recordElem, "DATETIME_PRECISION", ssDATETIME_PRECISION, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "DATETIME_PRECISION");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".CHARACTER_SET_NAME")) VarValue.AppendAttribute(recordElem, "CHARACTER_SET_NAME", ssCHARACTER_SET_NAME, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "CHARACTER_SET_NAME");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".COLLATION_NAME")) VarValue.AppendAttribute(recordElem, "COLLATION_NAME", ssCOLLATION_NAME, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "COLLATION_NAME");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".DTD_IDENTIFIER")) VarValue.AppendAttribute(recordElem, "DTD_IDENTIFIER", ssDTD_IDENTIFIER, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "DTD_IDENTIFIER");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".ROUTINE_TYPE")) VarValue.AppendAttribute(recordElem, "ROUTINE_TYPE", ssROUTINE_TYPE, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "ROUTINE_TYPE");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "specific_catalog") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".SPECIFIC_CATALOG")) variable.Value = ssSPECIFIC_CATALOG; else variable.Optimized = true;
			} else if (head == "specific_schema") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".SPECIFIC_SCHEMA")) variable.Value = ssSPECIFIC_SCHEMA; else variable.Optimized = true;
			} else if (head == "specific_name") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".SPECIFIC_NAME")) variable.Value = ssSPECIFIC_NAME; else variable.Optimized = true;
			} else if (head == "ordinal_position") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".ORDINAL_POSITION")) variable.Value = ssORDINAL_POSITION; else variable.Optimized = true;
			} else if (head == "parameter_mode") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".PARAMETER_MODE")) variable.Value = ssPARAMETER_MODE; else variable.Optimized = true;
			} else if (head == "parameter_name") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".PARAMETER_NAME")) variable.Value = ssPARAMETER_NAME; else variable.Optimized = true;
			} else if (head == "data_type") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".DATA_TYPE")) variable.Value = ssDATA_TYPE; else variable.Optimized = true;
			} else if (head == "character_maximum_length") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".CHARACTER_MAXIMUM_LENGTH")) variable.Value = ssCHARACTER_MAXIMUM_LENGTH; else variable.Optimized = true;
			} else if (head == "character_octet_length") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".CHARACTER_OCTET_LENGTH")) variable.Value = ssCHARACTER_OCTET_LENGTH; else variable.Optimized = true;
			} else if (head == "numeric_precision") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".NUMERIC_PRECISION")) variable.Value = ssNUMERIC_PRECISION; else variable.Optimized = true;
			} else if (head == "numeric_scale") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".NUMERIC_SCALE")) variable.Value = ssNUMERIC_SCALE; else variable.Optimized = true;
			} else if (head == "datetime_precision") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".DATETIME_PRECISION")) variable.Value = ssDATETIME_PRECISION; else variable.Optimized = true;
			} else if (head == "character_set_name") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".CHARACTER_SET_NAME")) variable.Value = ssCHARACTER_SET_NAME; else variable.Optimized = true;
			} else if (head == "collation_name") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".COLLATION_NAME")) variable.Value = ssCOLLATION_NAME; else variable.Optimized = true;
			} else if (head == "dtd_identifier") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".DTD_IDENTIFIER")) variable.Value = ssDTD_IDENTIFIER; else variable.Optimized = true;
			} else if (head == "routine_type") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".ROUTINE_TYPE")) variable.Value = ssROUTINE_TYPE; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdSPECIFIC_CATALOG)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdSPECIFIC_SCHEMA)) {
				return ChangedAttributes[1];
			} else if (key.Equals(IdSPECIFIC_NAME)) {
				return ChangedAttributes[2];
			} else if (key.Equals(IdORDINAL_POSITION)) {
				return ChangedAttributes[3];
			} else if (key.Equals(IdPARAMETER_MODE)) {
				return ChangedAttributes[4];
			} else if (key.Equals(IdPARAMETER_NAME)) {
				return ChangedAttributes[5];
			} else if (key.Equals(IdDATA_TYPE)) {
				return ChangedAttributes[6];
			} else if (key.Equals(IdCHARACTER_MAXIMUM_LENGTH)) {
				return ChangedAttributes[7];
			} else if (key.Equals(IdCHARACTER_OCTET_LENGTH)) {
				return ChangedAttributes[8];
			} else if (key.Equals(IdNUMERIC_PRECISION)) {
				return ChangedAttributes[9];
			} else if (key.Equals(IdNUMERIC_SCALE)) {
				return ChangedAttributes[10];
			} else if (key.Equals(IdDATETIME_PRECISION)) {
				return ChangedAttributes[11];
			} else if (key.Equals(IdCHARACTER_SET_NAME)) {
				return ChangedAttributes[12];
			} else if (key.Equals(IdCOLLATION_NAME)) {
				return ChangedAttributes[13];
			} else if (key.Equals(IdDTD_IDENTIFIER)) {
				return ChangedAttributes[14];
			} else if (key.Equals(IdROUTINE_TYPE)) {
				return ChangedAttributes[15];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdSPECIFIC_CATALOG)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdSPECIFIC_SCHEMA)) {
				return OptimizedAttributes[1];
			} else if (key.Equals(IdSPECIFIC_NAME)) {
				return OptimizedAttributes[2];
			} else if (key.Equals(IdORDINAL_POSITION)) {
				return OptimizedAttributes[3];
			} else if (key.Equals(IdPARAMETER_MODE)) {
				return OptimizedAttributes[4];
			} else if (key.Equals(IdPARAMETER_NAME)) {
				return OptimizedAttributes[5];
			} else if (key.Equals(IdDATA_TYPE)) {
				return OptimizedAttributes[6];
			} else if (key.Equals(IdCHARACTER_MAXIMUM_LENGTH)) {
				return OptimizedAttributes[7];
			} else if (key.Equals(IdCHARACTER_OCTET_LENGTH)) {
				return OptimizedAttributes[8];
			} else if (key.Equals(IdNUMERIC_PRECISION)) {
				return OptimizedAttributes[9];
			} else if (key.Equals(IdNUMERIC_SCALE)) {
				return OptimizedAttributes[10];
			} else if (key.Equals(IdDATETIME_PRECISION)) {
				return OptimizedAttributes[11];
			} else if (key.Equals(IdCHARACTER_SET_NAME)) {
				return OptimizedAttributes[12];
			} else if (key.Equals(IdCOLLATION_NAME)) {
				return OptimizedAttributes[13];
			} else if (key.Equals(IdDTD_IDENTIFIER)) {
				return OptimizedAttributes[14];
			} else if (key.Equals(IdROUTINE_TYPE)) {
				return OptimizedAttributes[15];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdSPECIFIC_CATALOG) {
				return ssSPECIFIC_CATALOG;
			} else if (key == IdSPECIFIC_SCHEMA) {
				return ssSPECIFIC_SCHEMA;
			} else if (key == IdSPECIFIC_NAME) {
				return ssSPECIFIC_NAME;
			} else if (key == IdORDINAL_POSITION) {
				return ssORDINAL_POSITION;
			} else if (key == IdPARAMETER_MODE) {
				return ssPARAMETER_MODE;
			} else if (key == IdPARAMETER_NAME) {
				return ssPARAMETER_NAME;
			} else if (key == IdDATA_TYPE) {
				return ssDATA_TYPE;
			} else if (key == IdCHARACTER_MAXIMUM_LENGTH) {
				return ssCHARACTER_MAXIMUM_LENGTH;
			} else if (key == IdCHARACTER_OCTET_LENGTH) {
				return ssCHARACTER_OCTET_LENGTH;
			} else if (key == IdNUMERIC_PRECISION) {
				return ssNUMERIC_PRECISION;
			} else if (key == IdNUMERIC_SCALE) {
				return ssNUMERIC_SCALE;
			} else if (key == IdDATETIME_PRECISION) {
				return ssDATETIME_PRECISION;
			} else if (key == IdCHARACTER_SET_NAME) {
				return ssCHARACTER_SET_NAME;
			} else if (key == IdCOLLATION_NAME) {
				return ssCOLLATION_NAME;
			} else if (key == IdDTD_IDENTIFIER) {
				return ssDTD_IDENTIFIER;
			} else if (key == IdROUTINE_TYPE) {
				return ssROUTINE_TYPE;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(16);
			OptimizedAttributes = new BitArray(16);
			if (other == null) return;
			ssSPECIFIC_CATALOG = (string) other.AttributeGet(IdSPECIFIC_CATALOG);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdSPECIFIC_CATALOG);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdSPECIFIC_CATALOG);
			ssSPECIFIC_SCHEMA = (string) other.AttributeGet(IdSPECIFIC_SCHEMA);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdSPECIFIC_SCHEMA);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdSPECIFIC_SCHEMA);
			ssSPECIFIC_NAME = (string) other.AttributeGet(IdSPECIFIC_NAME);
			ChangedAttributes[2] = other.ChangedAttributeGet(IdSPECIFIC_NAME);
			OptimizedAttributes[2] = other.OptimizedAttributeGet(IdSPECIFIC_NAME);
			ssORDINAL_POSITION = (decimal) other.AttributeGet(IdORDINAL_POSITION);
			ChangedAttributes[3] = other.ChangedAttributeGet(IdORDINAL_POSITION);
			OptimizedAttributes[3] = other.OptimizedAttributeGet(IdORDINAL_POSITION);
			ssPARAMETER_MODE = (string) other.AttributeGet(IdPARAMETER_MODE);
			ChangedAttributes[4] = other.ChangedAttributeGet(IdPARAMETER_MODE);
			OptimizedAttributes[4] = other.OptimizedAttributeGet(IdPARAMETER_MODE);
			ssPARAMETER_NAME = (string) other.AttributeGet(IdPARAMETER_NAME);
			ChangedAttributes[5] = other.ChangedAttributeGet(IdPARAMETER_NAME);
			OptimizedAttributes[5] = other.OptimizedAttributeGet(IdPARAMETER_NAME);
			ssDATA_TYPE = (string) other.AttributeGet(IdDATA_TYPE);
			ChangedAttributes[6] = other.ChangedAttributeGet(IdDATA_TYPE);
			OptimizedAttributes[6] = other.OptimizedAttributeGet(IdDATA_TYPE);
			ssCHARACTER_MAXIMUM_LENGTH = (long) other.AttributeGet(IdCHARACTER_MAXIMUM_LENGTH);
			ChangedAttributes[7] = other.ChangedAttributeGet(IdCHARACTER_MAXIMUM_LENGTH);
			OptimizedAttributes[7] = other.OptimizedAttributeGet(IdCHARACTER_MAXIMUM_LENGTH);
			ssCHARACTER_OCTET_LENGTH = (long) other.AttributeGet(IdCHARACTER_OCTET_LENGTH);
			ChangedAttributes[8] = other.ChangedAttributeGet(IdCHARACTER_OCTET_LENGTH);
			OptimizedAttributes[8] = other.OptimizedAttributeGet(IdCHARACTER_OCTET_LENGTH);
			ssNUMERIC_PRECISION = (long) other.AttributeGet(IdNUMERIC_PRECISION);
			ChangedAttributes[9] = other.ChangedAttributeGet(IdNUMERIC_PRECISION);
			OptimizedAttributes[9] = other.OptimizedAttributeGet(IdNUMERIC_PRECISION);
			ssNUMERIC_SCALE = (long) other.AttributeGet(IdNUMERIC_SCALE);
			ChangedAttributes[10] = other.ChangedAttributeGet(IdNUMERIC_SCALE);
			OptimizedAttributes[10] = other.OptimizedAttributeGet(IdNUMERIC_SCALE);
			ssDATETIME_PRECISION = (long) other.AttributeGet(IdDATETIME_PRECISION);
			ChangedAttributes[11] = other.ChangedAttributeGet(IdDATETIME_PRECISION);
			OptimizedAttributes[11] = other.OptimizedAttributeGet(IdDATETIME_PRECISION);
			ssCHARACTER_SET_NAME = (string) other.AttributeGet(IdCHARACTER_SET_NAME);
			ChangedAttributes[12] = other.ChangedAttributeGet(IdCHARACTER_SET_NAME);
			OptimizedAttributes[12] = other.OptimizedAttributeGet(IdCHARACTER_SET_NAME);
			ssCOLLATION_NAME = (string) other.AttributeGet(IdCOLLATION_NAME);
			ChangedAttributes[13] = other.ChangedAttributeGet(IdCOLLATION_NAME);
			OptimizedAttributes[13] = other.OptimizedAttributeGet(IdCOLLATION_NAME);
			ssDTD_IDENTIFIER = (string) other.AttributeGet(IdDTD_IDENTIFIER);
			ChangedAttributes[14] = other.ChangedAttributeGet(IdDTD_IDENTIFIER);
			OptimizedAttributes[14] = other.OptimizedAttributeGet(IdDTD_IDENTIFIER);
			ssROUTINE_TYPE = (string) other.AttributeGet(IdROUTINE_TYPE);
			ChangedAttributes[15] = other.ChangedAttributeGet(IdROUTINE_TYPE);
			OptimizedAttributes[15] = other.OptimizedAttributeGet(IdROUTINE_TYPE);
		}
		public bool IsDefault() {
			ENPARAMETERSEntityRecord defaultStruct = new ENPARAMETERSEntityRecord(null);
			if (this.ssSPECIFIC_CATALOG != defaultStruct.ssSPECIFIC_CATALOG) return false;
			if (this.ssSPECIFIC_SCHEMA != defaultStruct.ssSPECIFIC_SCHEMA) return false;
			if (this.ssSPECIFIC_NAME != defaultStruct.ssSPECIFIC_NAME) return false;
			if (this.ssORDINAL_POSITION != defaultStruct.ssORDINAL_POSITION) return false;
			if (this.ssPARAMETER_MODE != defaultStruct.ssPARAMETER_MODE) return false;
			if (this.ssPARAMETER_NAME != defaultStruct.ssPARAMETER_NAME) return false;
			if (this.ssDATA_TYPE != defaultStruct.ssDATA_TYPE) return false;
			if (this.ssCHARACTER_MAXIMUM_LENGTH != defaultStruct.ssCHARACTER_MAXIMUM_LENGTH) return false;
			if (this.ssCHARACTER_OCTET_LENGTH != defaultStruct.ssCHARACTER_OCTET_LENGTH) return false;
			if (this.ssNUMERIC_PRECISION != defaultStruct.ssNUMERIC_PRECISION) return false;
			if (this.ssNUMERIC_SCALE != defaultStruct.ssNUMERIC_SCALE) return false;
			if (this.ssDATETIME_PRECISION != defaultStruct.ssDATETIME_PRECISION) return false;
			if (this.ssCHARACTER_SET_NAME != defaultStruct.ssCHARACTER_SET_NAME) return false;
			if (this.ssCOLLATION_NAME != defaultStruct.ssCOLLATION_NAME) return false;
			if (this.ssDTD_IDENTIFIER != defaultStruct.ssDTD_IDENTIFIER) return false;
			if (this.ssROUTINE_TYPE != defaultStruct.ssROUTINE_TYPE) return false;
			return true;
		}
	} // ENPARAMETERSEntityRecord

} // OutSystems.NssExternalDatabaseMySqlCleverClaude
