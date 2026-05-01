using Reflex.Attributes;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Code.Player
{
    public class PlayerFacade : MonoBehaviour
    {
        [Inject] private PlayerInfo m_playerInfo;
        [SerializeField] private Rigidbody2D m_rb;
        [SerializeField] private Transform m_transform;

        private float m_baseGravityScale;
        private float m_moveSpeed;
        private float m_jumpVelocity;
        private float m_jumpDuration;
        private int m_groundLayerMask;
        
        private float m_horizontalInput;
        private int m_groundContacts;
        private bool m_facingRight = true;
        private float m_jumpTimer;
        private bool m_jumpRequested;

        private bool IsGrounded => m_groundContacts > 0;

        private void Start()
        {
            m_baseGravityScale = m_playerInfo.BaseGravityScale;
            m_moveSpeed = m_playerInfo.MoveSpeed;
            m_jumpVelocity = m_playerInfo.JumpVelocity;
            m_jumpDuration = m_playerInfo.JumpDuration;
            m_groundLayerMask = m_playerInfo.GroundLayer.value;

            m_rb.gravityScale = m_baseGravityScale;
        }

        private void Update()
        {
            m_horizontalInput = Input.GetAxisRaw("Horizontal");

            if (Input.GetButtonDown("Jump") && IsGrounded)
                m_jumpRequested = true;

            if (m_jumpTimer > 0f)
            {
                m_jumpTimer -= Time.deltaTime;
                if (m_jumpTimer <= 0f)
                    m_rb.gravityScale = m_baseGravityScale;
            }

            if ((m_horizontalInput > 0f && !m_facingRight) || (m_horizontalInput < 0f && m_facingRight))
            {
                Flip();
            }
        }

        private void FixedUpdate()
        {
            if (m_jumpRequested)
            {
                Jump();
                m_jumpRequested = false;
            }

            // jeden odczyt + jeden zapis
            Vector2 v = m_rb.linearVelocity;
            v.x = m_horizontalInput * m_moveSpeed;
            m_rb.linearVelocity = v;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (IsGroundCollision(collision))
            {
                m_groundContacts++;
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (IsGroundCollision(collision))
            {
                m_groundContacts--;
            }
        }

        private bool IsGroundCollision(Collision2D collision)
        {
            return (m_groundLayerMask & (1 << collision.gameObject.layer)) != 0;
        }

        private void Jump()
        {
            m_rb.gravityScale = 0f;
            Vector2 v = m_rb.linearVelocity;
            v.y = m_jumpVelocity;
            m_rb.linearVelocity = v;
            m_jumpTimer = m_jumpDuration;
        }

        private void Flip()
        {
            m_facingRight = !m_facingRight;
            Vector3 scale = m_transform.localScale;
            scale.x = -scale.x;
            m_transform.localScale = scale;
        }
    }
}