using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
   
    public float playerSpeed = 6;
    public float horizontalSpeed = 3;
    public float rightLimit = 5.5f;
    public float leftLimit = 5.5f;
    [SerializeField] bool isRunning;
    [SerializeField] bool isJumping;
    [SerializeField] GameObject charModel;
    [SerializeField] bool comingDown;


    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * playerSpeed, Space.World);
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            if (this.gameObject.transform.position.x > leftLimit)
            {
                transform.Translate(Vector3.left * Time.deltaTime * horizontalSpeed);
            }
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            if (this.gameObject.transform.position.x < rightLimit)
            { 
                transform.Translate(Vector3.left * Time.deltaTime * horizontalSpeed * -1);
            }
        }
        if (Input.GetKey(KeyCode.Space))
        {
            if(isJumping == false)
            {
                isJumping = true;
                charModel.GetComponent<Animator>().Play("Jump");
                StartCoroutine(JumpKey());

            }
        }
        if (isJumping == true)
        {
            if(comingDown== false)
            {
                transform.Translate(Vector3.up * Time.deltaTime * 6, Space.World);
            }
            else
            {
                transform.Translate(Vector3.up * Time.deltaTime * -6, Space.World);
            }
        }
    }
  
    IEnumerator JumpKey()
    {
        yield return new WaitForSeconds(0.525f);
        comingDown = true;
        yield return new WaitForSeconds(0.525f);
        charModel.GetComponent<Animator>().Play("Running");
        comingDown = false;
        isJumping = false;
    }
}
