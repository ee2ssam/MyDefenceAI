using UnityEngine;

public class LogicalOperator : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int i = 3;
        int j = 5;
        bool r = false;

        r = (i == 3) && (j != 3); // true && true -> true
        Debug.Log("r: " + r); //true

        r = (i != 3) || (j == 3); // false || false -> false
        Debug.Log("r: " + r); //false

        r = (i >= 5); // false
        Debug.Log("!r: " + !r); // true

        Debug.Log(false && true); //false

        Debug.Log((1 == 1) || (1 != 1)); // true || false -> true 

        Debug.Log(!(1 == 1)); //false

    }
}
