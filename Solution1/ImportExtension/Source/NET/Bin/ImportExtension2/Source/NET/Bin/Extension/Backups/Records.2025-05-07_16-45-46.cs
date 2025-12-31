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

namespace OutSystems.NssDBEntity {

	/// <summary>
	/// Structure <code>RCStudentRecord</code>
	/// </summary>
	[Serializable()]
	public partial struct RCStudentRecord: ISerializable, ITypedRecord<RCStudentRecord> {
		internal static readonly GlobalObjectKey IdStudent = GlobalObjectKey.Parse("2UmDmepsh0WSfJ_D1JexCA*2ZJDudQnFp8kpYB7QgYoJA");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Student")]
		public ENStudentEntityRecord ssENStudent;


		public static implicit operator ENStudentEntityRecord(RCStudentRecord r) {
			return r.ssENStudent;
		}

		public static implicit operator RCStudentRecord(ENStudentEntityRecord r) {
			RCStudentRecord res = new RCStudentRecord(null);
			res.ssENStudent = r;
			return res;
		}

		public BitArray ChangedAttributes {
			set {
				ssENStudent.ChangedAttributes = value;
			}
			get {
				return ssENStudent.ChangedAttributes;
			}
		}
		public BitArray OptimizedAttributes;

		public RCStudentRecord(params string[] dummy) {
			OptimizedAttributes = null;
			ssENStudent = new ENStudentEntityRecord(null);
		}

		public BitArray[] GetDefaultOptimizedValues() {
			BitArray[] all = new BitArray[1];
			all[0] = new BitArray(2, false);
			return all;
		}

		public BitArray[] AllOptimizedAttributes {
			set {
				if (value == null) {
					ssENStudent.OptimizedAttributes = GetDefaultOptimizedValues()[0];
				} else {
					ssENStudent.OptimizedAttributes = value[0];
				}
			}
			get {
				BitArray[] all = new BitArray[1];
				all[0] = ssENStudent.OptimizedAttributes;
				return all;
			}
		}

		/// <summary>
		/// Read a record from database
		/// </summary>
		/// <param name="r"> Data base reader</param>
		/// <param name="index"> index</param>
		public void Read(IDataReader r, ref int index) {
			ssENStudent.Read(r, ref index);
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
		public void ReadIM(RCStudentRecord r) {
			this = r;
		}


		public static bool operator == (RCStudentRecord a, RCStudentRecord b) {
			if (a.ssENStudent != b.ssENStudent) return false;
			return true;
		}

		public static bool operator != (RCStudentRecord a, RCStudentRecord b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(RCStudentRecord)) return false;
			return (this == (RCStudentRecord) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssENStudent.GetHashCode()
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

		public RCStudentRecord(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssENStudent = new ENStudentEntityRecord(null);
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssENStudent", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssENStudent' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssENStudent = (ENStudentEntityRecord) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
			ssENStudent.RecursiveReset();
		}

		public void InternalRecursiveSave() {
			ssENStudent.InternalRecursiveSave();
		}


		public RCStudentRecord Duplicate() {
			RCStudentRecord t;
			t.ssENStudent = (ENStudentEntityRecord) this.ssENStudent.Duplicate();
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
				ssENStudent.ToXml(this, recordElem, "Student", detailLevel - 1);
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "student") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Student")) variable.Value = ssENStudent; else variable.Optimized = true;
				variable.SetFieldName("student");
			}
			if (variable.Found && tail != null) variable.EvaluateFields(this, head, tail);
		}

		public bool ChangedAttributeGet(GlobalObjectKey key) {
			return ssENStudent.ChangedAttributeGet(key);
		}

		public bool OptimizedAttributeGet(GlobalObjectKey key) {
			return ssENStudent.OptimizedAttributeGet(key);
		}

		public object AttributeGet(GlobalObjectKey key) {
			if (key == IdStudent) {
				return ssENStudent;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssENStudent.FillFromOther((IRecord) other.AttributeGet(IdStudent));
		}
		public bool IsDefault() {
			RCStudentRecord defaultStruct = new RCStudentRecord(null);
			if (this.ssENStudent != defaultStruct.ssENStudent) return false;
			return true;
		}
	} // RCStudentRecord
}
