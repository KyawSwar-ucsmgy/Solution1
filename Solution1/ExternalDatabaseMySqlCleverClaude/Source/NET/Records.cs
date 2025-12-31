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

namespace OutSystems.NssExternalDatabaseMySqlCleverClaude {

	/// <summary>
	/// Structure <code>RCPARAMETERSRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCPARAMETERSRecord: ISerializable, ITypedRecord<RCPARAMETERSRecord> {
		internal static readonly GlobalObjectKey IdPARAMETERS = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*89gvO_MB5nJMAxILzur6ug");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("PARAMETERS")]
		public ENPARAMETERSEntityRecord ssENPARAMETERS;


		public static implicit operator ENPARAMETERSEntityRecord(RCPARAMETERSRecord r) {
			return r.ssENPARAMETERS;
		}

		public static implicit operator RCPARAMETERSRecord(ENPARAMETERSEntityRecord r) {
			RCPARAMETERSRecord res = new RCPARAMETERSRecord(null);
			res.ssENPARAMETERS = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENPARAMETERS.ChangedAttributes = value;
			}
			get {
				return ssENPARAMETERS.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCPARAMETERSRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENPARAMETERS = new ENPARAMETERSEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(16, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENPARAMETERS.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENPARAMETERS.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENPARAMETERS.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENPARAMETERS.Read(r, ref index);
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
		public void ReadIM(RCPARAMETERSRecord r) {
			this = r;
		}


		public static bool operator == (RCPARAMETERSRecord a, RCPARAMETERSRecord b) {
			if (a.ssENPARAMETERS != b.ssENPARAMETERS) return false;
			return true;
		}

		public static bool operator != (RCPARAMETERSRecord a, RCPARAMETERSRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCPARAMETERSRecord)) return false;
			return (this == (RCPARAMETERSRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENPARAMETERS.GetHashCode()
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

		public RCPARAMETERSRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENPARAMETERS = new ENPARAMETERSEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENPARAMETERS", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENPARAMETERS' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENPARAMETERS = (ENPARAMETERSEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENPARAMETERS.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENPARAMETERS.InternalRecursiveSave();
		}


		public RCPARAMETERSRecord Duplicate() {
			RCPARAMETERSRecord t;
			t.ssENPARAMETERS = (ENPARAMETERSEntityRecord) this.ssENPARAMETERS.Duplicate();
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
				ssENPARAMETERS.ToXml(this, recordElem, "PARAMETERS", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "parameters") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".PARAMETERS")) variable.Value = ssENPARAMETERS; else variable.Optimized = true;
				variable.SetFieldName("parameters");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENPARAMETERS.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENPARAMETERS.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdPARAMETERS) {
				return ssENPARAMETERS;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENPARAMETERS.FillFromOther((IRecord) other.AttributeGet(IdPARAMETERS));
		}
		public bool IsDefault() {
			RCPARAMETERSRecord defaultStruct = new RCPARAMETERSRecord(null);
			if (this.ssENPARAMETERS != defaultStruct.ssENPARAMETERS) return false;
			return true;
		}
	} // RCPARAMETERSRecord
}
