using System;
using System.Collections;
using System.Data;
using System.Runtime.Serialization;
using System.Reflection;
using System.Xml;
using OutSystems.ObjectKeys;
using OutSystems.RuntimeCommon;
using OutSystems.HubEdition.RuntimePlatform;
using OutSystems.HubEdition.RuntimePlatform.Db;
using OutSystems.Internal.Db;

namespace OutSystems.NssExternalDatabaseUsingMySQLServer {

	/// <summary>
	/// Structure <code>RCAPPLICABLE_ROLESRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCAPPLICABLE_ROLESRecord: ISerializable, ITypedRecord<RCAPPLICABLE_ROLESRecord> {
		internal static readonly GlobalObjectKey IdAPPLICABLE_ROLES = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*jxgfricMNtu8zzhSjGVcOQ");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("APPLICABLE_ROLES")]
		public ENAPPLICABLE_ROLESEntityRecord ssENAPPLICABLE_ROLES;


		public static implicit operator ENAPPLICABLE_ROLESEntityRecord(RCAPPLICABLE_ROLESRecord r) {
			return r.ssENAPPLICABLE_ROLES;
		}

		public static implicit operator RCAPPLICABLE_ROLESRecord(ENAPPLICABLE_ROLESEntityRecord r) {
			RCAPPLICABLE_ROLESRecord res = new RCAPPLICABLE_ROLESRecord(null);
			res.ssENAPPLICABLE_ROLES = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENAPPLICABLE_ROLES.ChangedAttributes = value;
			}
			get {
				return ssENAPPLICABLE_ROLES.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCAPPLICABLE_ROLESRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENAPPLICABLE_ROLES = new ENAPPLICABLE_ROLESEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(9, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENAPPLICABLE_ROLES.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENAPPLICABLE_ROLES.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENAPPLICABLE_ROLES.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENAPPLICABLE_ROLES.Read(r, ref index);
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
		public void ReadIM(RCAPPLICABLE_ROLESRecord r) {
			this = r;
		}


		public static bool operator == (RCAPPLICABLE_ROLESRecord a, RCAPPLICABLE_ROLESRecord b) {
			if (a.ssENAPPLICABLE_ROLES != b.ssENAPPLICABLE_ROLES) return false;
			return true;
		}

		public static bool operator != (RCAPPLICABLE_ROLESRecord a, RCAPPLICABLE_ROLESRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCAPPLICABLE_ROLESRecord)) return false;
			return (this == (RCAPPLICABLE_ROLESRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENAPPLICABLE_ROLES.GetHashCode()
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

		public RCAPPLICABLE_ROLESRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENAPPLICABLE_ROLES = new ENAPPLICABLE_ROLESEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENAPPLICABLE_ROLES", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENAPPLICABLE_ROLES' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENAPPLICABLE_ROLES = (ENAPPLICABLE_ROLESEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENAPPLICABLE_ROLES.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENAPPLICABLE_ROLES.InternalRecursiveSave();
		}


		public RCAPPLICABLE_ROLESRecord Duplicate() {
			RCAPPLICABLE_ROLESRecord t;
			t.ssENAPPLICABLE_ROLES = (ENAPPLICABLE_ROLESEntityRecord) this.ssENAPPLICABLE_ROLES.Duplicate();
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Record");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
			}
			if (detailLevel > 0) {
				ssENAPPLICABLE_ROLES.ToXml(this, recordElem, "APPLICABLE_ROLES", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "applicable_roles") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".APPLICABLE_ROLES")) variable.Value = ssENAPPLICABLE_ROLES; else variable.Optimized = true;
				variable.SetFieldName("applicable_roles");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENAPPLICABLE_ROLES.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENAPPLICABLE_ROLES.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdAPPLICABLE_ROLES) {
				return ssENAPPLICABLE_ROLES;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENAPPLICABLE_ROLES.FillFromOther((IRecord) other.AttributeGet(IdAPPLICABLE_ROLES));
		}
		public bool IsDefault() {
			RCAPPLICABLE_ROLESRecord defaultStruct = new RCAPPLICABLE_ROLESRecord(null);
			if (this.ssENAPPLICABLE_ROLES != defaultStruct.ssENAPPLICABLE_ROLES) return false;
			return true;
		}
	} // RCAPPLICABLE_ROLESRecord
}
