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

namespace OutSystems.NssDBEntity {

	public class ENStudentEntityConfiguration {
		private static object config;
		private static string PhysicalTableName {
			get {
				try {
					Type EntityConfiguration = Type.GetType("OutSystems.HubEdition.RuntimePlatform.Db.EntityConfiguration,OutSystems.HubEdition.RuntimePlatform");
					if (EntityConfiguration != null) {
						if (config == null) {
							config = EntityConfiguration.GetMethod("GetEntityConfiguration", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { "61a5cd43-553d-4f47-a6f0-538582d68e1d", "1f720d4f-138a-4ebb-b6e1-a267810dc651", "Student", "StudentTabelName"}); 
						}
						return EntityConfiguration.GetProperty("PhysicalTableName").GetValue(config).ToString();
					} else {
						return "StudentTabelName"; 
					}
				} catch {
					return "StudentTabelName"; 
				}
			}
		}
		public static string GetPhysicalTableName() {
			return PhysicalTableName; 
		}
	}

	public sealed partial class ENStudentEntity {
		private static readonly System.Collections.Generic.Dictionary<string, string> entityAttributes = new System.Collections.Generic.Dictionary<string, string>() {
			{ "name", "Name"
			}
			, { "age", "Age"
			}
			, { "studentid", "StudentId"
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
			return ENStudentEntityConfiguration.GetPhysicalTableName();
		}
	} // ENStudentEntity

	/// <summary>
	/// Entity <code>ENStudentEntityRecord</code> that represents the Service Studio entity
	///  <code>Student</code> <p> Description: </p>
	/// </summary>
	[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityRecordDetails("Student", "Tw1yH4oTu0624aJngQ3GUQ", "Q82lYT1VR0+m8FOFgtaOHQ", 0, "StudentTabelName", null)]
	[Serializable()]
	public partial struct ENStudentEntityRecord: ISerializable, ITypedRecord<ENStudentEntityRecord>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdName = GlobalObjectKey.Parse("Q82lYT1VR0+m8FOFgtaOHQ*a4m2cK5XHE2ew7r5Z0_bWg");
		internal static readonly GlobalObjectKey IdAge = GlobalObjectKey.Parse("Q82lYT1VR0+m8FOFgtaOHQ*AaLjeSe2W0iLbTHnfvqiNg");
		internal static readonly GlobalObjectKey IdStudentId = GlobalObjectKey.Parse("Q82lYT1VR0+m8FOFgtaOHQ*7PA4ZtXPnUWfkiNHxEcxZQ");

		public static void EnsureInitialized() {}
		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Name", 50, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("Name")]
		private string _ssName;
		public string ssName {
			get {
				return _ssName;
			}
			set {
				if ((_ssName!=value) || OptimizedAttributes[0]) {
					ChangedAttributes[0] = true;
					_ssName = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("Age", 50, false, false, false, true)]
		[System.Xml.Serialization.XmlElement("Age")]
		private string _ssAge;
		public string ssAge {
			get {
				return _ssAge;
			}
			set {
				if ((_ssAge!=value) || OptimizedAttributes[1]) {
					ChangedAttributes[1] = true;
					_ssAge = value;
				}
			}
		}

		[OutSystems.HubEdition.RuntimePlatform.MetaInformation.EntityAttributeDetails("StudentId", 0, true, true, false, true)]
		[System.Xml.Serialization.XmlElement("StudentId")]
		private long _ssStudentId;
		public long ssStudentId {
			get {
				return _ssStudentId;
			}
			set {
				if ((_ssStudentId!=value) || OptimizedAttributes[2]) {
					ChangedAttributes = new BitArray(3, true);
					_ssStudentId = value;
				}
			}
		}


		public BitArray ChangedAttributes;

		public BitArray OptimizedAttributes;

		public ENStudentEntityRecord(params string[] dummy) {
			ChangedAttributes = new BitArray(3, true);
			OptimizedAttributes = new BitArray(3, false);
			_ssName = "";
			_ssAge = "";
			_ssStudentId = 0L;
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
			ssName = r.ReadText(index++, "Student.Name", "");
			ssAge = r.ReadText(index++, "Student.Age", "");
			ssStudentId = r.ReadLongInteger(index++, "Student.StudentId", 0L);
			ChangedAttributes = new BitArray(3, false);
			OptimizedAttributes = new BitArray(3, false);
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
		public void ReadIM(ENStudentEntityRecord r) {
			this = r;
		}


		public static bool operator == (ENStudentEntityRecord a, ENStudentEntityRecord b) {
			if (a.ssName != b.ssName) return false;
			if (a.ssAge != b.ssAge) return false;
			if (a.ssStudentId != b.ssStudentId) return false;
			return true;
		}

		public static bool operator != (ENStudentEntityRecord a, ENStudentEntityRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(ENStudentEntityRecord)) return false;
			return (this == (ENStudentEntityRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssName.GetHashCode()
				^ ssAge.GetHashCode()
				^ ssStudentId.GetHashCode()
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

		public ENStudentEntityRecord(SerializationInfo info, StreamingContext context) {
			ChangedAttributes = new BitArray(3, true);
			OptimizedAttributes = new BitArray(3, false);
			_ssName = "";
			_ssAge = "";
			_ssStudentId = 0L;
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("_ssName", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssName' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssName = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssAge", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssAge' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssAge = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("_ssStudentId", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named '_ssStudentId' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				_ssStudentId = (long) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public ENStudentEntityRecord Duplicate() {
			ENStudentEntityRecord t;
			t._ssName = this._ssName;
			t._ssAge = this._ssAge;
			t._ssStudentId = this._ssStudentId;
			t.ChangedAttributes = new BitArray(3);
			t.OptimizedAttributes = new BitArray(3);
			for (int i = 0; i < 3; i++) {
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
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Name")) VarValue.AppendAttribute(recordElem, "Name", ssName, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Name");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Age")) VarValue.AppendAttribute(recordElem, "Age", ssAge, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Age");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".StudentId")) VarValue.AppendAttribute(recordElem, "StudentId", ssStudentId, detailLevel, TypeKind.LongInteger); else VarValue.AppendOptimizedAttribute(recordElem, "StudentId");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "name") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Name")) variable.Value = ssName; else variable.Optimized = true;
			} else if (head == "age") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Age")) variable.Value = ssAge; else variable.Optimized = true;
			} else if (head == "studentid") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".StudentId")) variable.Value = ssStudentId; else variable.Optimized = true;
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdName)) {
				return ChangedAttributes[0];
			} else if (key.Equals(IdAge)) {
				return ChangedAttributes[1];
			} else if (key.Equals(IdStudentId)) {
				return ChangedAttributes[2];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			if (key.Equals(IdName)) {
				return OptimizedAttributes[0];
			} else if (key.Equals(IdAge)) {
				return OptimizedAttributes[1];
			} else if (key.Equals(IdStudentId)) {
				return OptimizedAttributes[2];
			} else {
				throw new Exception("Invalid key");
			}
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdName) {
				return ssName;
			} else if (key == IdAge) {
				return ssAge;
			} else if (key == IdStudentId) {
				return ssStudentId;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			ChangedAttributes = new BitArray(3);
			OptimizedAttributes = new BitArray(3);
			if (other == null) return;
			ssName = (string) other.AttributeGet(IdName);
			ChangedAttributes[0] = other.ChangedAttributeGet(IdName);
			OptimizedAttributes[0] = other.OptimizedAttributeGet(IdName);
			ssAge = (string) other.AttributeGet(IdAge);
			ChangedAttributes[1] = other.ChangedAttributeGet(IdAge);
			OptimizedAttributes[1] = other.OptimizedAttributeGet(IdAge);
			ssStudentId = (long) other.AttributeGet(IdStudentId);
			ChangedAttributes[2] = other.ChangedAttributeGet(IdStudentId);
			OptimizedAttributes[2] = other.OptimizedAttributeGet(IdStudentId);
		}
		public bool IsDefault() {
			ENStudentEntityRecord defaultStruct = new ENStudentEntityRecord(null);
			if (this.ssName != defaultStruct.ssName) return false;
			if (this.ssAge != defaultStruct.ssAge) return false;
			if (this.ssStudentId != defaultStruct.ssStudentId) return false;
			return true;
		}
	} // ENStudentEntityRecord

} // OutSystems.NssDBEntity
