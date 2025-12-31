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

namespace OutSystems.NssCSV {

	/// <summary>
	/// Structure <code>RCCSVDataRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCCSVDataRecord: ISerializable, ITypedRecord<RCCSVDataRecord> {
		internal static readonly GlobalObjectKey IdCSVData = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*KLu3KGnN+UdkSG3zc4sVzw");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("CSVData")]
		public STCSVDataStructure ssSTCSVData;


		public static implicit operator STCSVDataStructure(RCCSVDataRecord r) {
			return r.ssSTCSVData;
		}

		public static implicit operator RCCSVDataRecord(STCSVDataStructure r) {
			RCCSVDataRecord res = new RCCSVDataRecord(null);
			res.ssSTCSVData = r;
			return res;
		}

		public BitArray OptimizedAttributes;

		public RCCSVDataRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssSTCSVData = new STCSVDataStructure(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = null;
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
				} else {
					ssSTCSVData.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = null;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssSTCSVData.Read(r, ref index);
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
		public void ReadIM(RCCSVDataRecord r) {
			this = r;
		}


		public static bool operator == (RCCSVDataRecord a, RCCSVDataRecord b) {
			if (a.ssSTCSVData != b.ssSTCSVData) return false;
			return true;
		}

		public static bool operator != (RCCSVDataRecord a, RCCSVDataRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCCSVDataRecord)) return false;
			return (this == (RCCSVDataRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssSTCSVData.GetHashCode()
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

		public RCCSVDataRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssSTCSVData = new STCSVDataStructure(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssSTCSVData", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssSTCSVData' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssSTCSVData = (STCSVDataStructure) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssSTCSVData.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssSTCSVData.InternalRecursiveSave();
		}


		public RCCSVDataRecord Duplicate() {
			RCCSVDataRecord t;
			t.ssSTCSVData = (STCSVDataStructure) this.ssSTCSVData.Duplicate();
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
				ssSTCSVData.ToXml(this, recordElem, "CSVData", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "csvdata") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".CSVData")) variable.Value = ssSTCSVData; else variable.Optimized = true;
				variable.SetFieldName("csvdata");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			throw new Exception("Method not Supported");
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdCSVData) {
				return ssSTCSVData;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssSTCSVData.FillFromOther((IRecord) other.AttributeGet(IdCSVData));
		}
		public bool IsDefault() {
			RCCSVDataRecord defaultStruct = new RCCSVDataRecord(null);
			if (this.ssSTCSVData != defaultStruct.ssSTCSVData) return false;
			return true;
		}
	} // RCCSVDataRecord
}
