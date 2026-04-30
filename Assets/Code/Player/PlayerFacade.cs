using UnityEngine;

namespace Code.Player
{
    public class PlayerFacade : MonoBehaviour
    {
        [Header("Komponenty")]
        [SerializeField] private Rigidbody2D m_rb;

        [Header("Dane")]
        [SerializeField] private PlayerData m_data;

        private float m_horizontalInput;
        private int m_groundContacts;
        private bool m_facingRight = true;
        private float m_jumpTimer;

        private bool IsGrounded => m_groundContacts > 0;

        private void Start()
        {
            m_rb.gravityScale = m_data.BaseGravityScale;
        }

        private void Update()
        {
            m_horizontalInput = Input.GetAxisRaw("Horizontal");

            if (Input.GetButtonDown("Jump") && IsGrounded)
            {
                Jump();
            }

            if (m_jumpTimer > 0f)
            {
                m_jumpTimer -= Time.deltaTime;
                if (m_jumpTimer <= 0f)
                {
                    m_rb.gravityScale = m_data.BaseGravityScale;
                }
            }

            if (m_horizontalInput > 0 && !m_facingRight)
            {
                Flip();
            }
            else if (m_horizontalInput < 0 && m_facingRight)
            {
                Flip();
            }
        }

        private void FixedUpdate()
        {
            m_rb.linearVelocity = new Vector2(m_horizontalInput * m_data.MoveSpeed, m_rb.linearVelocity.y);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (IsGroundCollision(collision)) m_groundContacts++;
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (IsGroundCollision(collision)) m_groundContacts--;
        }

        private bool IsGroundCollision(Collision2D collision)
        {
            int layerBit = 1 << collision.gameObject.layer;
            return (m_data.GroundLayer.value & layerBit) != 0;
        }

        private void Jump()
        {
            m_rb.gravityScale = 0f;
            m_rb.linearVelocity = new Vector2(m_rb.linearVelocity.x, m_data.JumpVelocity);
            m_jumpTimer = m_data.JumpDuration;
        }

        private void Flip()
        {
            m_facingRight = !m_facingRight;
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
}