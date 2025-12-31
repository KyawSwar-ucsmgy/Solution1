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

namespace OutSystems.NssExternalDatabaseUsingMySQLServer {

	public class ENAPPLICABLE_ROLESEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "492e6f3c-620f-4f4f-91ac-332aa2d8919d", "331eb474-d504-450b-a834-411f1288b004", "APPLICABLE_ROLES", "`information_schema`.`APPLICABLE_ROLES`"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "`information_schema`.`APPLICABLE_ROLES`"; 
					}
				} catch {
					return "`information_schema`.`APPLICABLE_ROLES`"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENAPPLICABLE_ROLESEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "user", "USER"
			}
			, { "host", "HOST"
			}
			, { "grantee", "GRANTEE"
			}
			, { "grantee_host", "GRANTEE_HOST"
			}
			, { "role_name", "ROLE_NAME"
			}
			, { "role_host", "ROLE_HOST"
			}
			, { "is_grantable", "IS_GRANTABLE"
			}
			, { "is_default", "IS_DEFAULT"
			}
			, { "is_mandatory", "IS_MANDATORY"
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
			return ENAPPLICABLE_ROLESEntityConfiguration.GetPhysicalTableName();
		}
	} // ENAPPLICABLE_ROLESEntity

	/// <summary>
	/// Entity <code>ENAPPLICABLE_ROLESEntityRecord</code> that represents the Service Studio entity
	///  <code>APPLICABLE_ROLES</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("APPLICABLE_ROLES", "dLQeMwTVC0WoNEEfEoiwBA", "PG8uSQ9iT0+RrDMqotiRnQ", 0, "`information_schema`.`APPLICABLE_ROLES`", null)]
	[Serializable()]
	public partial struct ENAPPLICABLE_ROLESEntityRecord: ISerializable, ITypedRecord<ENAPPLICABLE_ROLESEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdUSER = GlobalObjectKey.Parse("PG8uSQ9iT0+RrDMqotiRnQ*s9NPRdDWUkCxnQYZrQgPgg");
		internal static readonly GlobalObjectKey IdHOST = GlobalObjectKey.Parse("PG8uSQ9iT0+RrDMqotiRnQ*DxMxV7iigU+TTp7fxzCurA");
		internal static readonly GlobalObjectKey IdGRANTEE = GlobalObjectKey.Parse("PG8uSQ9iT0+RrDMqotiRnQ*99G43YuaXkmjs26smRpXqg");
		internal static readonly GlobalObjectKey IdGRANTEE_HOST = GlobalObjectKey.Parse("PG8uSQ9iT0+RrDMqotiRnQ*69hUsbccnEuYiiGCqRJG4A");
		internal static readonly GlobalObjectKey IdROLE_NAME = GlobalObjectKey.Parse("PG8uSQ9iT0+RrDMqotiRnQ*O4JEEzb220+zqjQSS2xQQQ");
		internal static readonly GlobalObjectKey IdROLE_HOST = GlobalObjectKey.Parse("PG8uSQ9iT0+RrDMqotiRnQ*dPGs1k5dSEOIpNVmjAGGug");
		internal static readonly GlobalObjectKey IdIS_GRANTABLE = GlobalObjectKey.Parse("PG8uSQ9iT0+RrDMqotiRnQ*lWQwwozRF06GyUFxB1XJ0A");
		internal static readonly GlobalObjectKey IdIS_DEFAULT = GlobalObjectKey.Parse("PG8uSQ9iT0+RrDMqotiRnQ*JNYHzff_SUWqJs03RsWIjg");
		internal static readonly GlobalObjectKey IdIS_MANDATORY = GlobalObjectKey.Parse("PG8uSQ9iT0+RrDMqotiRnQ*Wa508QyaOEq7RCGuS7miVQ");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("USER", 97, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("USER")]
		private string _ssUSER;
		public string ssUSER {
			get {
				return _ssUSER;
			}
			set {
				if ((_ssUSER!=value) || OptimizedAttributes[0]) {
					ChangedAttributes[0] = true;
					_ssUSER = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("HOST", 256, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("HOST")]
		private string _ssHOST;
		public string ssHOST {
			get {
				return _ssHOST;
			}
			set {
				if ((_ssHOST!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssHOST = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("GRANTEE", 97, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("GRANTEE")]
		private string _ssGRANTEE;
		public string ssGRANTEE {
			get {
				return _ssGRANTEE;
			}
			set {
				if ((_ssGRANTEE!=value) || OptimizedAttributes[2]) {
					ChangedAttributes[2] = true;
					_ssGRANTEE = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("GRANTEE_HOST", 256, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("GRANTEE_HOST")]
		private string _ssGRANTEE_HOST;
		public string ssGRANTEE_HOST {
			get {
				return _ssGRANTEE_HOST;
			}
			set {
				if ((_ssGRANTEE_HOST!=value) || OptimizedAttributes[3]) {
					ChangedAttributes[3] = true;
					_ssGRANTEE_HOST = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("ROLE_NAME", 255, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("ROLE_NAME")]
		private string _ssROLE_NAME;
		public string ssROLE_NAME {
			get {
				return _ssROLE_NAME;
			}
			set {
				if ((_ssROLE_NAME!=value) || OptimizedAttributes[4]) {
					ChangedAttributes[4] = true;
					_ssROLE_NAME = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("ROLE_HOST", 256, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("ROLE_HOST")]
		private string _ssROLE_HOST;
		public string ssROLE_HOST {
			get {
				return _ssROLE_HOST;
			}
			set {
				if ((_ssROLE_HOST!=value) || OptimizedAttributes[5]) {
					ChangedAttributes[5] = true;
					_ssROLE_HOST = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("IS_GRANTABLE", 3, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("IS_GRANTABLE")]
		private string _ssIS_GRANTABLE;
		public string ssIS_GRANTABLE {
			get {
				return _ssIS_GRANTABLE;
			}
			set {
				if ((_ssIS_GRANTABLE!=value) || OptimizedAttributes[6]) {
					ChangedAttributes[6] = true;
					_ssIS_GRANTABLE = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("IS_DEFAULT", 3, false, false, false, false)]
		[System.Xml.Serialization.XmlElement("IS_DEFAULT")]
		private string _ssIS_DEFAULT;
		public string ssIS_DEFAULT {
			get {
				return _ssIS_DEFAULT;
			}
			set {
				if ((_ssIS_DEFAULT!=value) || OptimizedAttributes[7]) {
					ChangedAttributes[7] = true;
					_ssIS_DEFAULT = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("IS_MANDATORY", 3, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("IS_MANDATORY")]
		private string _ssIS_MANDATORY;
		public string ssIS_MANDATORY {
			get {
				return _ssIS_MANDATORY;
			}
			set {
				if ((_ssIS_MANDATORY!=value) || OptimizedAttributes[8]) {
					ChangedAttributes[8] = true;
					_ssIS_MANDATORY = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENAPPLICABLE_ROLESEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(9, true);
			OptimizedAttributes = new BitArray(9, false);
			_ssUSER = "";
			_ssHOST = "";
			_ssGRANTEE = "";
			_ssGRANTEE_HOST = "";
			_ssROLE_NAME = "";
			_ssROLE_HOST = "";
			_ssIS_GRANTABLE = "";
			_ssIS_DEFAULT = "";
			_ssIS_MANDATORY = "";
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
			ssUSER = r.ReadText(index++, "APPLICABLE_ROLES.USER", "");
			ssHOST = r.ReadText(index++, "APPLICABLE_ROLES.HOST", "");
			ssGRANTEE = r.ReadText(index++, "APPLICABLE_ROLES.GRANTEE", "");
			ssGRANTEE_HOST = r.ReadText(index++, "APPLICABLE_ROLES.GRANTEE_HOST", "");
			ssROLE_NAME = r.ReadText(index++, "APPLICABLE_ROLES.ROLE_NAME", "");
			ssROLE_HOST = r.ReadText(index++, "APPLICABLE_ROLES.ROLE_HOST", "");
			ssIS_GRANTABLE = r.ReadText(index++, "APPLICABLE_ROLES.IS_GRANTABLE", "");
			ssIS_DEFAULT = r.ReadText(index++, "APPLICABLE_ROLES.IS_DEFAULT", "");
			ssIS_MANDATORY = r.ReadText(index++, "APPLICABLE_ROLES.IS_MANDATORY", "");
			ChangedAttributes = new BitArray(9, false);
			OptimizedAttributes = new BitArray(9, false);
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
		public void ReadIM(ENAPPLICABLE_ROLESEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENAPPLICABLE_ROLESEntityRecord a, ENAPPLICABLE_ROLESEntityRecord b) {
			if (a.ssUSER != b.ssUSER) return false;
			if (a.ssHOST != b.ssHOST) return false;
			if (a.ssGRANTEE != b.ssGRANTEE) return false;
			if (a.ssGRANTEE_HOST != b.ssGRANTEE_HOST) return false;
			if (a.ssROLE_NAME != b.ssROLE_NAME) return false;
			if (a.ssROLE_HOST != b.ssROLE_HOST) return false;
			if (a.ssIS_GRANTABLE != b.ssIS_GRANTABLE) return false;
			if (a.ssIS_DEFAULT != b.ssIS_DEFAULT) return false;
			if (a.ssIS_MANDATORY != b.ssIS_MANDATORY) return false;
			return true;
		}

		public static bool operator != (ENAPPLICABLE_ROLESEntityRecord a, ENAPPLICABLE_ROLESEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENAPPLICABLE_ROLESEntityRecord)) return false;
			return (this == (ENAPPLICABLE_ROLESEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssUSER.GetHashCode()
				^ ssHOST.GetHashCode()
				^ ssGRANTEE.GetHashCode()
				^ ssGRANTEE_HOST.GetHashCode()
				^ ssROLE_NAME.GetHashCode()
				^ ssROLE_HOST.GetHashCode()
				^ ssIS_GRANTABLE.GetHashCode()
				^ ssIS_DEFAULT.GetHashCode()
				^ ssIS_MANDATORY.GetHashCode()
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

		public ENAPPLICABLE_ROLESEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(9, true);
			OptimizedAttributes = new BitArray(9, false);
			_ssUSER = "";
			_ssHOST = "";
			_ssGRANTEE = "";
			_ssGRANTEE_HOST = "";
			_ssROLE_NAME = "";
			_ssROLE_HOST = "";
			_ssIS_GRANTABLE = "";
			_ssIS_DEFAULT = "";
			_ssIS_MANDATORY = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssUSER", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssUSER' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssUSER = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssHOST", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssHOST' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssHOST = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssGRANTEE", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssGRANTEE' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssGRANTEE = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssGRANTEE_HOST", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssGRANTEE_HOST' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssGRANTEE_HOST = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssROLE_NAME", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssROLE_NAME' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssROLE_NAME = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssROLE_HOST", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssROLE_HOST' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssROLE_HOST = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssIS_GRANTABLE", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssIS_GRANTABLE' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssIS_GRANTABLE = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssIS_DEFAULT", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssIS_DEFAULT' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssIS_DEFAULT = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssIS_MANDATORY", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssIS_MANDATORY' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssIS_MANDATORY = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENAPPLICABLE_ROLESEntityRecord Duplicate() {
			ENAPPLICABLE_ROLESEntityRecord t;
			t._ssUSER = this._ssUSER;
			t._ssHOST = this._ssHOST;
			t._ssGRANTEE = this._ssGRANTEE;
			t._ssGRANTEE_HOST = this._ssGRANTEE_HOST;
			t._ssROLE_NAME = this._ssROLE_NAME;
			t._ssROLE_HOST = this._ssROLE_HOST;
			t._ssIS_GRANTABLE = this._ssIS_GRANTABLE;
			t._ssIS_DEFAULT = this._ssIS_DEFAULT;
			t._ssIS_MANDATORY = this._ssIS_MANDATORY;
			t.ChangedAttributes = new BitArray(9);
			t.OptimizedAttributes = new BitArray(9);
			for (int i = 0; i < 9; i++) {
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
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".USER")) VarValue.AppendAttribute(recordElem, "USER", ssUSER, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "USER");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".HOST")) VarValue.AppendAttribute(recordElem, "HOST", ssHOST, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "HOST");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".GRANTEE")) VarValue.AppendAttribute(recordElem, "GRANTEE", ssGRANTEE, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "GRANTEE");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".GRANTEE_HOST")) VarValue.AppendAttribute(recordElem, "GRANTEE_HOST", ssGRANTEE_HOST, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "GRANTEE_HOST");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".ROLE_NAME")) VarValue.AppendAttribute(recordElem, "ROLE_NAME", ssROLE_NAME, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "ROLE_NAME");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".ROLE_HOST")) VarValue.AppendAttribute(recordElem, "ROLE_HOST", ssROLE_HOST, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "ROLE_HOST");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".IS_GRANTABLE")) VarValue.AppendAttribute(recordElem, "IS_GRANTABLE", ssIS_GRANTABLE, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "IS_GRANTABLE");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".IS_DEFAULT")) VarValue.AppendAttribute(recordElem, "IS_DEFAULT", ssIS_DEFAULT, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "IS_DEFAULT");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".IS_MANDATORY")) VarValue.AppendAttribute(recordElem, "IS_MANDATORY", ssIS_MANDATORY, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "IS_MANDATORY");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "user") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".USER")) variable.Value = ssUSER; else variable.Optimized = true;
			} else if (head == "host") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".HOST")) variable.Value = ssHOST; else variable.Optimized = true;
			} else if (head == "grantee") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".GRANTEE")) variable.Value = ssGRANTEE; else variable.Optimized = true;
			} else if (head == "grantee_host") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".GRANTEE_HOST")) variable.Value = ssGRANTEE_HOST; else variable.Optimized = true;
			} else if (head == "role_name") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".ROLE_NAME")) variable.Value = ssROLE_NAME; else variable.Optimized = true;
			} else if (head == "role_host") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".ROLE_HOST")) variable.Value = ssROLE_HOST; else variable.Optimized = true;
			} else if (head == "is_grantable") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".IS_GRANTABLE")) variable.Value = ssIS_GRANTABLE; else variable.Optimized = true;
			} else if (head == "is_default") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".IS_DEFAULT")) variable.Value = ssIS_DEFAULT; else variable.Optimized = true;
			} else if (head == "is_mandatory") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".IS_MANDATORY")) variable.Value = ssIS_MANDATORY; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdUSER)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdHOST)) {
				return ChangedAttributes[1];
			} else if (key.Equals(IdGRANTEE)) {
				return ChangedAttributes[2];
			} else if (key.Equals(IdGRANTEE_HOST)) {
				return ChangedAttributes[3];
			} else if (key.Equals(IdROLE_NAME)) {
				return ChangedAttributes[4];
			} else if (key.Equals(IdROLE_HOST)) {
				return ChangedAttributes[5];
			} else if (key.Equals(IdIS_GRANTABLE)) {
				return ChangedAttributes[6];
			} else if (key.Equals(IdIS_DEFAULT)) {
				return ChangedAttributes[7];
			} else if (key.Equals(IdIS_MANDATORY)) {
				return ChangedAttributes[8];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdUSER)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdHOST)) {
				return OptimizedAttributes[1];
			} else if (key.Equals(IdGRANTEE)) {
				return OptimizedAttributes[2];
			} else if (key.Equals(IdGRANTEE_HOST)) {
				return OptimizedAttributes[3];
			} else if (key.Equals(IdROLE_NAME)) {
				return OptimizedAttributes[4];
			} else if (key.Equals(IdROLE_HOST)) {
				return OptimizedAttributes[5];
			} else if (key.Equals(IdIS_GRANTABLE)) {
				return OptimizedAttributes[6];
			} else if (key.Equals(IdIS_DEFAULT)) {
				return OptimizedAttributes[7];
			} else if (key.Equals(IdIS_MANDATORY)) {
				return OptimizedAttributes[8];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdUSER) {
				return ssUSER;
			} else if (key == IdHOST) {
				return ssHOST;
			} else if (key == IdGRANTEE) {
				return ssGRANTEE;
			} else if (key == IdGRANTEE_HOST) {
				return ssGRANTEE_HOST;
			} else if (key == IdROLE_NAME) {
				return ssROLE_NAME;
			} else if (key == IdROLE_HOST) {
				return ssROLE_HOST;
			} else if (key == IdIS_GRANTABLE) {
				return ssIS_GRANTABLE;
			} else if (key == IdIS_DEFAULT) {
				return ssIS_DEFAULT;
			} else if (key == IdIS_MANDATORY) {
				return ssIS_MANDATORY;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(9);
			OptimizedAttributes = new BitArray(9);
			if (other == null) return;
			ssUSER = (string) other.AttributeGet(IdUSER);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdUSER);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdUSER);
			ssHOST = (string) other.AttributeGet(IdHOST);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdHOST);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdHOST);
			ssGRANTEE = (string) other.AttributeGet(IdGRANTEE);
			ChangedAttributes[2] = other.ChangedAttributeGet(IdGRANTEE);
			OptimizedAttributes[2] = other.OptimizedAttributeGet(IdGRANTEE);
			ssGRANTEE_HOST = (string) other.AttributeGet(IdGRANTEE_HOST);
			ChangedAttributes[3] = other.ChangedAttributeGet(IdGRANTEE_HOST);
			OptimizedAttributes[3] = other.OptimizedAttributeGet(IdGRANTEE_HOST);
			ssROLE_NAME = (string) other.AttributeGet(IdROLE_NAME);
			ChangedAttributes[4] = other.ChangedAttributeGet(IdROLE_NAME);
			OptimizedAttributes[4] = other.OptimizedAttributeGet(IdROLE_NAME);
			ssROLE_HOST = (string) other.AttributeGet(IdROLE_HOST);
			ChangedAttributes[5] = other.ChangedAttributeGet(IdROLE_HOST);
			OptimizedAttributes[5] = other.OptimizedAttributeGet(IdROLE_HOST);
			ssIS_GRANTABLE = (string) other.AttributeGet(IdIS_GRANTABLE);
			ChangedAttributes[6] = other.ChangedAttributeGet(IdIS_GRANTABLE);
			OptimizedAttributes[6] = other.OptimizedAttributeGet(IdIS_GRANTABLE);
			ssIS_DEFAULT = (string) other.AttributeGet(IdIS_DEFAULT);
			ChangedAttributes[7] = other.ChangedAttributeGet(IdIS_DEFAULT);
			OptimizedAttributes[7] = other.OptimizedAttributeGet(IdIS_DEFAULT);
			ssIS_MANDATORY = (string) other.AttributeGet(IdIS_MANDATORY);
			ChangedAttributes[8] = other.ChangedAttributeGet(IdIS_MANDATORY);
			OptimizedAttributes[8] = other.OptimizedAttributeGet(IdIS_MANDATORY);
		}
		public bool IsDefault() {
			ENAPPLICABLE_ROLESEntityRecord defaultStruct = new ENAPPLICABLE_ROLESEntityRecord(null);
			if (this.ssUSER != defaultStruct.ssUSER) return false;
			if (this.ssHOST != defaultStruct.ssHOST) return false;
			if (this.ssGRANTEE != defaultStruct.ssGRANTEE) return false;
			if (this.ssGRANTEE_HOST != defaultStruct.ssGRANTEE_HOST) return false;
			if (this.ssROLE_NAME != defaultStruct.ssROLE_NAME) return false;
			if (this.ssROLE_HOST != defaultStruct.ssROLE_HOST) return false;
			if (this.ssIS_GRANTABLE != defaultStruct.ssIS_GRANTABLE) return false;
			if (this.ssIS_DEFAULT != defaultStruct.ssIS_DEFAULT) return false;
			if (this.ssIS_MANDATORY != defaultStruct.ssIS_MANDATORY) return false;
			return true;
		}
	} // ENAPPLICABLE_ROLESEntityRecord

} // OutSystems.NssExternalDatabaseUsingMySQLServer
