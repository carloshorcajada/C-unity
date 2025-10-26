using System;
using UnityEngine;

public class ArmMechanic : MonoBehaviour
{
    [Header("Properties arm")]
    [SerializeField] private Transform[] bones;
    [SerializeField] private Transform targetArm;
    [SerializeField] private int frequency = 5;
    [SerializeField] private bool useIK = false;
    [SerializeField] private float maxStretch = 1f;
    [SerializeField] private float velocityArmExtend = 1f;
    [SerializeField] private GameObject meshRender;

    [Header("Dependencies")]
    [SerializeField] private CameraRaycast cameraRaycast;


    private int count; 
    private float[] boneLengths;
    private Transform mainBone;
    private Transform[] controllers;
    private float totalLenght;
    private float strech = 1f;
  

    public event Action OnHitObject;
    

    private void OnEnable()
    {
        cameraRaycast.OnControlMesh += ControlUseIK;        
    }
    private void OnDisable()
    {
        cameraRaycast.OnControlMesh -= ControlUseIK;
    }


    void Start()
    {
        mainBone = bones[0];
        count = bones.Length;

        controllers = new Transform[count];
        boneLengths = new float[count];

        //pickUp = false;

        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("Controller_" + i);

            go.transform.position = bones[i].position;
            go.transform.rotation = bones[i].rotation;
            controllers[i] = go.transform;
        }

        CalculateDistance();
        CalculeTotalLengths();
    }    

    private void LateUpdate()
    {
        if (useIK)
        {
            ControlRender(true);
            FabrikSolve();
            RotateBones();
            CopyControllersToBones();
            if(strech == maxStretch)
            {
                OnHitObject?.Invoke();
            }
        }
        else
        {
            ControlRender(false);
        }
    }

    private void FabrikSolve()
    {       
        CalculeMaxLenTarget();

        Vector3[] positions = new Vector3[count];
        for (int i = 0; i < count; i++) positions[i] = controllers[i].position;

        for (int iter = 0; iter < frequency; iter++)
        {
            // Forward
            positions[count - 1] = targetArm.position;

            for (int i = count - 2; i >= 0; i--)
            {
                Vector3 dir = (positions[i] - positions[i + 1]).normalized;
                positions[i] = positions[i + 1] + dir * boneLengths[i] * strech;//
            }

            // Backward
            positions[0] = mainBone.position;

            for (int i = 1; i < count; i++)
            {
                Vector3 dir = (positions[i] - positions[i - 1]).normalized;
                positions[i] = positions[i - 1] + dir * boneLengths[i - 1] * strech; //
            }
        }

        for (int i = 0; i < count; i++)
        {
            //Fase de pruebas
            //controllers[i].position = Vector3.Lerp(controllers[i].position, positions[i], speedChangeArm * Time.deltaTime);
            controllers[i].position = positions[i];
        }
    }
    private void RotateBones()
    {
        for (int i = 0; i < count - 1; i++)
        {
            Vector3 currentPos = controllers[i].position;
            Vector3 nextPos = controllers[i + 1].position;
            Vector3 direction = (nextPos - currentPos).normalized;

            if (direction.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRotation = Quaternion.FromToRotation(Vector3.up, direction);

                //Fase de pruebas
                //controllers[i].rotation = Quaternion.Slerp(controllers[i].rotation, targetRotation, speedChangeArm * Time.deltaTime); 
                controllers[i].rotation = targetRotation;


            }
        }
    }

    private void CalculateDistance()
    {
        for (int i = 0; i < count - 1; i++)
        {
            boneLengths[i] = (controllers[i].position - controllers[i + 1].position).magnitude;
        }
    }

    private void CopyControllersToBones()
    {
        for (int i = 0; i < count; i++)
        {

            //Variaciones para darle un efectou otro (esta en fase de pruebas)
            //bones[i].position = Vector3.SmoothDamp(bones[i].position, controllers[i].position, ref velocities[i], 1f / speedChangeArm);
            //bones[i].position = Vector3.Lerp(bones[i].position, controllers[i].position, speedChangeArm * Time.deltaTime);
            bones[i].SetPositionAndRotation(controllers[i].position, controllers[i].rotation);
        }
    }

    private void ControlUseIK(bool useInverseKinematics)
    {
        useIK = useInverseKinematics;
    }

    private void CalculeTotalLengths()
    {
        totalLenght = 0f;
        for (int i = 0; i < count - 1; i++)
        {
            totalLenght += boneLengths[i];
        }
    }

    private void CalculeMaxLenTarget()
    {
        float targetDistance = (mainBone.position - targetArm.position).magnitude; 
        strech = targetDistance / totalLenght;       
    }

    private void ControlRender(bool render)
    {
        meshRender.GetComponent<SkinnedMeshRenderer>().enabled = render;
    }

    
}
