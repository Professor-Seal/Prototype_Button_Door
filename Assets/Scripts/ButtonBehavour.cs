using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class ButtonBehavour : MonoBehaviour
{
    [SerializeField] DoorBehavoir _doorBehavoir;
    [SerializeField] bool _isDoorOpenButton;
    [SerializeField] bool _isDoorClosedButton;

    float _buttonSizeY;
    Vector3 _buttonUpPos;
    Vector3 _buttonDownPos;
    float _buttonDelay = 0.2f;
    bool _isPressingButton = false;
    public GameObject _door;

    private void Awake()
    {
        _buttonSizeY = transform.localScale.y / 2;
        _buttonUpPos = transform.position;
        _buttonDownPos = new Vector3(transform.position.x, transform.position.y - _buttonSizeY, transform.position.z);
    }

    private void Update()
    {

       // if (_isPressingButton)
       // {
       //     MoveSwitchDown();
       // }
       // else if (!_isPressingButton)
       // {
       //     MoveButtonUp();
       // }
    }

    //public void MoveSwitchDown()
    //{
    //    if (transform.position != _buttonDownPos)
    //   {
    //        transform.position = Vector3.MoveTowards(transform.position, _buttonDownPos, _buttonSpd * Time.deltaTime);
    //    }
    //}

    //public void MoveButtonUp()
    //{
    //    if (transform.position != _buttonUpPos)
    //    {
    //        transform.position = Vector3.MoveTowards(transform.position, _buttonUpPos, _buttonSpd * Time.deltaTime);
    //    }
    //}

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            _isPressingButton = !_isPressingButton;

            if (_isDoorOpenButton && !_doorBehavoir._isDoorOpen)
            {
                
                _doorBehavoir._isDoorOpen = !_doorBehavoir._isDoorOpen;
            }
            if (_isDoorClosedButton && _doorBehavoir._isDoorOpen)
            {
                _doorBehavoir._isDoorOpen = !_doorBehavoir._isDoorOpen;
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            StartCoroutine(ButtonUpDelay(_buttonDelay));
        }
    }

    IEnumerator ButtonUpDelay(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        _isPressingButton = false;
    }
}
