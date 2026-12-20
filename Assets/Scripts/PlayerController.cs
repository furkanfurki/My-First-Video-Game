using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Bunu eklemek InputSystem paketini kullanılabilmesini ve varlıktaki tüm işlemlere erişebilmemi sağlar.
    public InputActionAsset InputActions;

    // Kullanmak istediğim her işlem için özel değişkenler oluşturuyorum.
    private InputAction m_moveAction;
    private InputAction m_lookAction;
    private InputAction m_jumpAction;

    // X ve Y eksenini saklamak için iki adet özel Vector2 değişkeni oluşturdum.
    private Vector2 m_moveAmt;
    private Vector2 m_lookAmt;

    private Rigidbody m_rigidbody;
    // private Animator m_animator;

    public float moveSpeed = 5f;
    public float rotateSpeed = 5f;
    // public float jumpSpeed = 5f;

    // Eylem Haritasını kullanabilmem için önce OnEnable yönteminin etkinleştirilmesi lazım. Etkinleştirildiğinde, eylem haritasındaki tüm eylemler kullanılabilir.
    private void OnEnable()
    {
        InputActions.FindActionMap("Player").Enable();
    }

    // Bu karakter kapatıldığında veya yok edildiğinde Eylem Haritasını devre dışı bırakır.
    private void OnDisable()
    {
        InputActions.FindActionMap("Player").Disable();
    }

    private void Awake()
    {
        m_moveAction = InputSystem.actions.FindAction("Move");
        m_lookAction = InputSystem.actions.FindAction("Look");
        m_jumpAction = InputSystem.actions.FindAction("Jump");

        m_rigidbody = GetComponent<Rigidbody>();
        // m_animator = GetComponent<Animator>();
    }

    void Start()
    {
        
    }

    void Update()
    {
        // Düğmelere basılıp basılmadığını anlayabilmem için.
        m_moveAmt = m_moveAction.ReadValue<Vector2>();
        m_lookAmt = m_lookAction.ReadValue<Vector2>();

        /* Kontrol etmek için. 
        WasReleasedThisFrame() düğmenin bırakıldığını algılar ve yalnızca bir kare boyunca çalışır.
        WasPressedThisFrame() fonksiyonu, düğmenin basılıp basılmadığını algılar ve yalnızca bir kare boyunca çalışır.
        IsPressed(), bir düğmenin basılı tutulması durumunda kullanılır ve birden fazla kare boyunca çalışabilir. */
        /* if (m_jumpAction.WasPressedThisFrame())
        {
            Jump();
        } */
        // transform.Translate(walkSpeed * Time.deltaTime * Vector3.forward);
    }

    // Impulse.ForceMode'unu kullanıyorum ve Y eksenindeki konuma Rigidbody kuvveti ekliyorum.
    public void Jump()
    {
        m_rigidbody.AddForceAtPosition(new Vector3(0, 0.5f, 0), Vector3.up, ForceMode.Impulse);
        // m_animator.SetTrigger("Jump");
    }

    private void FixedUpdate()
    {
        Move();
        Rotating();
    }

    private void Move()
    {
        // m_animator.SetFloat("Speed", m_moveAmt.y);
        /* m_rigidbody.MovePosition kullanılarak hareket ettirilir. Karakter ileri geri hareket eder. Y ekseninde m.moveAmt değeri, walkSpeed ile çarpılır ve bu da 
        Time.deltaTime ile çarpılır. */
        m_rigidbody.MovePosition(m_rigidbody.position + transform.forward * m_moveAmt.y * moveSpeed * Time.deltaTime);
    }

    private void Rotating()
    {
        if(m_moveAmt.y != 0)
        {
            float rotationAmount = m_lookAmt.x * rotateSpeed * Time.deltaTime;
            /* Quaternion'lar tüm dönüşleri temsil eder. Euler z ekseni etrafında z derece, x ekseni etrafında x derece ve y ekseni etrafında y derece (bu sırayla) döndürme
            işlemi gerçekleştirir*/
            Quaternion deltaRotation = Quaternion.Euler(0, rotationAmount, 0);
            m_rigidbody.MoveRotation(m_rigidbody.rotation * deltaRotation);
        }
    }
}
