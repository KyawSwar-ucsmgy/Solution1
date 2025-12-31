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

namespace OutSystems.NssRandomNumberGuess {

	/// <summary>
	/// Structure <code>STGuessResultStructure</code> that represents the Service Studio structure
	///  <code>GuessResult</code> <p> Description: </p>
	/// </summary>
	[Serializable()]
	public partial struct STGuessResultStructure: ISerializable, ITypedRecord<STGuessResultStructure>, ISimpleRecord {
		internal static readonly GlobalObjectKey IdMessage = GlobalObjectKey.Parse("flYDteFyOEmZPbVs8uQozQ*pepICcyyHUeeiYRe0nZ_4w");
		internal static readonly GlobalObjectKey IdIsCorrect = GlobalObjectKey.Parse("flYDteFyOEmZPbVs8uQozQ*zmEkJ0JKu0yAxmfCozPU0w");

		public static void EnsureInitialized() {}
		[System.Xml.Serialization.XmlElement("Message")]
		public string ssMessage;

		[System.Xml.Serialization.XmlElement("IsCorrect")]
		public bool ssIsCorrect;


		public BitArray OptimizedAttributes;

		public STGuessResultStructure(params string[] dummy) {
			OptimizedAttributes = null;
			ssMessage = "";
			ssIsCorrect = false;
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
			ssMessage = r.ReadText(index++, "GuessResult.Message", "");
			ssIsCorrect = r.ReadBoolean(index++, "GuessResult.IsCorrect", false);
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
		public void ReadIM(STGuessResultStructure r) {
			this = r;
		}


		public static bool operator == (STGuessResultStructure a, STGuessResultStructure b) {
			if (a.ssMessage != b.ssMessage) return false;
			if (a.ssIsCorrect != b.ssIsCorrect) return false;
			return true;
		}

		public static bool operator != (STGuessResultStructure a, STGuessResultStructure b) {
			return !(a==b);
		}

		public override bool Equals(object o) {
			if (o.GetType() != typeof(STGuessResultStructure)) return false;
			return (this == (STGuessResultStructure) o);
		}

		public override int GetHashCode() {
			try {
				return base.GetHashCode()
				^ ssMessage.GetHashCode()
				^ ssIsCorrect.GetHashCode()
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

		public STGuessResultStructure(SerializationInfo info, StreamingContext context) {
			OptimizedAttributes = null;
			ssMessage = "";
			ssIsCorrect = false;
			Type objInfo = this.GetType();
			FieldInfo fieldInfo = null;
			fieldInfo = objInfo.GetField("ssMessage", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssMessage' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssMessage = (string) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
			fieldInfo = objInfo.GetField("ssIsCorrect", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null) {
				throw new Exception("The field named 'ssIsCorrect' was not found.");
			}
			if (fieldInfo.FieldType.IsSerializable) {
				ssIsCorrect = (bool) info.GetValue(fieldInfo.Name, fieldInfo.FieldType);
			}
		}

		public void RecursiveReset() {
		}

		public void InternalRecursiveSave() {
		}


		public STGuessResultStructure Duplicate() {
			STGuessResultStructure t;
			t.ssMessage = this.ssMessage;
			t.ssIsCorrect = this.ssIsCorrect;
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
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".Message")) VarValue.AppendAttribute(recordElem, "Message", ssMessage, detailLevel, TypeKind.Text); else VarValue.AppendOptimizedAttribute(recordElem, "Message");
				if (!VarValue.FieldIsOptimized(parent, fieldName + ".IsCorrect")) VarValue.AppendAttribute(recordElem, "IsCorrect", ssIsCorrect, detailLevel, TypeKind.Boolean); else VarValue.AppendOptimizedAttribute(recordElem, "IsCorrect");
			} else {
				VarValue.AppendDeferredEvaluationElement(recordElem);
			}
		}

		public void EvaluateFields(VarValue variable, Object parent, String baseName, String fields) {
			String head = VarValue.GetHead(fields);
			String tail = VarValue.GetTail(fields);
			variable.Found = false;
			if (head == "message") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".Message")) variable.Value = ssMessage; else variable.Optimized = true;
			} else if (head == "iscorrect") {
				if (!VarValue.FieldIsOptimized(parent, baseName + ".IsCorrect")) variable.Value = ssIsCorrect; else variable.Optimized = true;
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
			if (key == IdMessage) {
				return ssMessage;
			} else if (key == IdIsCorrect) {
				return ssIsCorrect;
			} else {
				throw new Exception("Invalid key");
			}
		}
		public void FillFromOther(IRecord other) {
			if (other == null) return;
			ssMessage = (string) other.AttributeGet(IdMessage);
			ssIsCorrect = (bool) other.AttributeGet(IdIsCorrect);
		}
		public bool IsDefault() {
			STGuessResultStructure defaultStruct = new STGuessResultStructure(null);
			if (this.ssMessage != defaultStruct.ssMessage) return false;
			if (this.ssIsCorrect != defaultStruct.ssIsCorrect) return false;
			return true;
		}
	} // STGuessResultStructure

} // OutSystems.NssRandomNumberGuess
