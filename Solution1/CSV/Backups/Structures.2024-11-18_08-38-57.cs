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

namespace OutSystems.NssCSV {

	/// <summary>
	/// Structure <code>STCSVDataStructure</code> that represents the Service Studio structure
	///  <code>CSVData</code> <p> Description: </p>
	/// </summary>
	[Serializable()]
	public partial struct STCSVDataStructure: ISerializable, ITypedRecord<STCSVDataStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdName = GlobalObjectKey.Parse("8P8UWq6jvEWzX0MhklfkUw*AHvEOjDSWkefV4Z_rkWeug");
		internal static readonly GlobalObjectKey IdPhone_Number = GlobalObjectKey.Parse("8P8UWq6jvEWzX0MhklfkUw*S7DSrOtgCEK5GOuc8xFmqA");
		internal static readonly GlobalObjectKey IdAddress = GlobalObjectKey.Parse("8P8UWq6jvEWzX0MhklfkUw*ucyPMvos6EOtifon7RRPaQ");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Name")]
		public string ssName;

		[System.Xml.Serialization.XmlElement("Phone_Number")]
		public string ssPhone_Number;

		[System.Xml.Serialization.XmlElement("Address")]
		public string ssAddress;


		public BitArray OptimizedAttributes;

		public STCSVDataStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssName = "";
			ssPhone_Number = "";
			ssAddress = "";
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
			ssName = r.ReadText(index++, "CSVData.Name", "");
			ssPhone_Number = r.ReadText(index++, "CSVData.Phone_Number", "");
			ssAddress = r.ReadText(index++, "CSVData.Address", "");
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
		public void ReadIM(STCSVDataStructure r) {
			this = r;
		}


		public static bool operator == (STCSVDataStructure a, STCSVDataStructure b) {
			if (a.ssName != b.ssName) return false;
			if (a.ssPhone_Number != b.ssPhone_Number) return false;
			if (a.ssAddress != b.ssAddress) return false;
			return true;
		}

		public static bool operator != (STCSVDataStructure a, STCSVDataStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STCSVDataStructure)) return false;
			return (this == (STCSVDataStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssName.GetHashCode()
				^ ssPhone_Number.GetHashCode()
				^ ssAddress.GetHashCode()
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

		public STCSVDataStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssName = "";
			ssPhone_Number = "";
			ssAddress = "";
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssName", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssName' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssName = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssPhone_Number", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssPhone_Number' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssPhone_Number = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssAddress", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssAddress' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssAddress = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public STCSVDataStructure Duplicate() {
			STCSVDataStructure t;
			t.ssName = this.ssName;
			t.ssPhone_Number = this.ssPhone_Number;
			t.ssAddress = this.ssAddress;
			t.OptimizedAttributes = null;
			return t;
		}

		IRecord IRecord.Duplicate() {
			return Duplicate();
		}

		public void ToXml(Object parent, System.Xml.XmlElement baseElem, String fieldName, int detailLevel) {
			System.Xml.XmlElement recordElem = VarValue.AppendChild(baseElem, "Structure");
			if (fieldName != null) {
				VarValue.AppendAttribute(recordElem, "debug.field", fieldName);
				fieldName = fieldName.ToLowerInvariant();
			}
			if (detailLevel > 0) {
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Name")) VarValue.AppendAttribute(recordElem, "Name", ssName, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Name");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Phone_Number")) VarValue.AppendAttribute(recordElem, "Phone_Number", ssPhone_Number, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Phone_Number");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Address")) VarValue.AppendAttribute(recordElem, "Address", ssAddress, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Address");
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
			} else if (head == "phone_number") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Phone_Number")) variable.Value = ssPhone_Number; else variable.Optimized = true;
			} else if (head == "address") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Address")) variable.Value = ssAddress; else variable.Optimized = true;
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
			if (key == IdName) {
				return ssName;
			} else if (key == IdPhone_Number) {
				return ssPhone_Number;
			} else if (key == IdAddress) {
				return ssAddress;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssName = (string) other.AttributeGet(IdName);
			ssPhone_Number = (string) other.AttributeGet(IdPhone_Number);
			ssAddress = (string) other.AttributeGet(IdAddress);
		}
		public bool IsDefault() {
			STCSVDataStructure defaultStruct = new STCSVDataStructure(null);
			if (this.ssName != defaultStruct.ssName) return false;
			if (this.ssPhone_Number != defaultStruct.ssPhone_Number) return false;
			if (this.ssAddress != defaultStruct.ssAddress) return false;
			return true;
		}
	} // STCSVDataStructure

} // OutSystems.NssCSV
