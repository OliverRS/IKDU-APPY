using UnityEngine;
using TMPro;

public class mathscript : MonoBehaviour
{

    public TextMeshProUGUI OurText;
    private int startingNumber = 0;
    private int currentNumber;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OurText.text = startingNumber.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void addNumber(int numberToAdd)
    {
        
        currentNumber = currentNumber + numberToAdd;
        OurText.text = currentNumber.ToString();

    }


    public void minusNumber(int numberToMinus)
    {
        currentNumber = currentNumber - numberToMinus;
        OurText.text = currentNumber.ToString();
    }




}
