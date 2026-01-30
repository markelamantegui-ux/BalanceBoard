using UnityEngine;
using System.IO.Ports;
using System;
public class SerialInputController : MonoBehaviour
{
    [Header("CONFIGURACIÓN DE CONEXIÓN")]
    public string portName = "COM8";    // <--- Confirma tu puerto
    public int baudRate = 115200;
    public bool enableSimulation = false;

    [Header("AJUSTES DE JUEGO")]
    public float moveSpeed = 20.0f;     // Velocidad directa (Pon entre 15 y 25)
    public float maxTiltAngle = 20.0f;  // 20 grados reales = 100% velocidad
    public float deadzone = 2.0f;       // Zona muerta

    // Referencias internas
    private Rigidbody rb;
    private SerialPort stream;
    private float inputPitch = 0f;
    private float inputRoll = 0f;
    private float lastDataTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (!enableSimulation)
        {
            try
            {
                stream = new SerialPort(portName, baudRate);
                stream.ReadTimeout = 20;
                stream.Open();
            }
            catch (Exception e) { Debug.Log("Error conexión: " + e.Message); }
        }
    }

    void Update()
    {
        if (enableSimulation)
        {
            inputPitch = Mathf.Sin(Time.time * 2.0f) * 15.0f;
            inputRoll = 0;
        }
        else
        {
            ReadSerialData();
        }
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        // 1. ZONA MUERTA
        float finalPitch = (Mathf.Abs(inputPitch) < deadzone) ? 0 : inputPitch;
        float finalRoll = (Mathf.Abs(inputRoll) < deadzone) ? 0 : inputRoll;

        // 2. CALCULAR DIRECCIÓN (0 a 1)
        float moveX = finalRoll / maxTiltAngle;
        float moveZ = finalPitch / maxTiltAngle;

        // Limitar a 1
        moveX = Mathf.Clamp(moveX, -1f, 1f);
        moveZ = Mathf.Clamp(moveZ, -1f, 1f);

        // 3. APLICAR VELOCIDAD DIRECTA
        // Esto es lo que hacía que el juego fuera rápido y preciso.
        // Mantenemos la velocidad Y original (gravedad) y controlamos X y Z.
        Vector3 targetVelocity = new Vector3(moveX * moveSpeed, rb.linearVelocity.y, moveZ * moveSpeed);

        rb.linearVelocity = targetVelocity;
    }

    void ReadSerialData()
    {
        if (stream == null || !stream.IsOpen) return;

        try
        {
            // Leemos el dato
            string data = stream.ReadLine();

            // Limpiamos el buffer inmediatamente para que no se acumule retraso
            stream.DiscardInBuffer();

            // --- INICIO CÓDIGO TEST DE LATENCIA ---
            // Calculamos cuánto tiempo ha pasado desde el último dato recibido
            float currentTime = Time.realtimeSinceStartup;
            float msGap = (currentTime - lastDataTime) * 1000f; // Convertir a milisegundos

            // Imprimimos solo si el valor es lógico (evitamos el primer frame que da error)
            if (msGap > 0 && msGap < 1000)
            {
                // Busca este mensaje en la Consola de Unity
                Debug.Log($"⚡ GAP entre datos: {msGap:F2} ms");
            }

            lastDataTime = currentTime;
            // --- FIN CÓDIGO TEST DE LATENCIA ---

            if (!string.IsNullOrEmpty(data))
            {
                string[] parts = data.Split(',');
                if (parts.Length == 2)
                {
                    inputPitch = float.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture);
                    inputRoll = float.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);
                }
            }
        }
        catch { }
    }

    void OnDestroy()
    {
        if (stream != null && stream.IsOpen) stream.Close();
    }
}