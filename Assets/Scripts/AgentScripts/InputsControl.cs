using Unity.Mathematics;
using UnityEngine;

public class InputsControl : MonoBehaviour
{
    public int _BodyPartsCount;
    public BodyPartsContainer BodyPartsContainer;
    [SerializeField] Transform _Head;
    [SerializeField] Transform _Torso;
    public bool LeftFootOnFloor;
    public bool RightFootOnFloor; 
    public float[] _Inputs;

    float MaxJointSpeed = 400;

    float time = 0;
    Transform Dummy;
    public float DisToDummy;
    public float MaxDisToDummy;

    // Angle + speed per joint, plus the extra inputs set at the end of FixedUpdate.
    // SavingSystem uses this too, so a save is matched to the right input count.
    public const int ExtraInputs = 8;
    public static int GetInputCount(int bodyPartsCount) => bodyPartsCount * 2 + ExtraInputs;

    void Awake()
    {
        Dummy = GenerationManager.Instance.Dummy.transform;
        MaxDisToDummy = math.abs(Dummy.position.x - _Torso.transform.position.x);
        _BodyPartsCount = BodyPartsContainer._BodyParts.Length;
        _Inputs = new float[GetInputCount(_BodyPartsCount)];
        
    }

    public void SetFootSensorData(bool state, bool IsRight)
    {
       if(IsRight) {RightFootOnFloor = state; return;}
       LeftFootOnFloor = state;
    }

    void FixedUpdate()
    {
        time += Time.fixedDeltaTime;

        for (int i = 0; i < BodyPartsContainer._BodyParts.Length; i++)
        {
            HingeJoint2D bodyPart = BodyPartsContainer._BodyParts[i];

            JointAngleLimits2D lim = bodyPart.limits;
            float normalizedangle = Mathf.InverseLerp(lim.min, lim.max, bodyPart.jointAngle) * 2f - 1f;

            float speedNorm = Mathf.Clamp(bodyPart.jointSpeed / MaxJointSpeed, -1f, 1f);


            _Inputs[i] = normalizedangle;
            _Inputs[i + _BodyPartsCount] = speedNorm;
        }

        //_Inputs[_Inputs.Length - 1] = Mathf.Sin(Time.time);
        _Inputs[_Inputs.Length - 1] = Mathf.Clamp01(Mathf.InverseLerp(-3, 1.3f, _Head.position.y));
        float rad = _Torso.transform.eulerAngles.z * Mathf.Deg2Rad;
        _Inputs[_Inputs.Length - 2] = Mathf.Sin(rad);
        _Inputs[_Inputs.Length - 3] = Mathf.Cos(rad); 
        _Inputs[_Inputs.Length - 4] = Mathf.Sin(time * 2f * Mathf.PI);
        _Inputs[_Inputs.Length - 5] = Mathf.Cos(time * 2f * Mathf.PI);
        _Inputs[_Inputs.Length - 6] = RightFootOnFloor ? 1 : 0;
        _Inputs[_Inputs.Length - 7] = LeftFootOnFloor ? 1 : 0;
        DisToDummy = math.abs(Dummy.position.x - _Torso.transform.position.x);
        _Inputs[_Inputs.Length - 8]  = Mathf.Clamp01(Mathf.InverseLerp(0, MaxDisToDummy, DisToDummy));
    }
}
