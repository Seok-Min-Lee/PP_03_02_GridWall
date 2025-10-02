using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class Ctrl : MonoBehaviour
{
    public static Ctrl Instance;

    [SerializeField] private GridMaker gridMaker;
    [SerializeField] private Popup popup;

    private List<Panel> panels = new List<Panel>();
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        CreateGridView();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            CreateGridView();
        }
    }
    public void CreateGridView()
    {
        StartCoroutine(Cor());

        IEnumerator Cor()
        {
            // Hide
            foreach (Panel panel in panels)
            {
                panel.Hide();
                yield return null;
            }

            yield return new WaitForSeconds(.5f);

            // Create
            panels.Clear();
            gridMaker.CreateGrid();
            for (int i = 0; i < gridMaker.Elements.Count; i++)
            {
                Panel pb = gridMaker.Elements[i].GetComponent<Panel>();
                pb.Init(i, Statics.sprites[i]);

                panels.Add(pb);
            }

            //Show
            foreach (Panel panel in panels)
            {
                panel.Show();
                yield return null;
            }
        }
    }
    public void OpenPopup(int id)
    {
        popup.Init(Statics.sprites[id]);
        popup.Open();
    }
    public void ClosePopup()
    {
        popup.Close();
    }
}
