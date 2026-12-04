using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AgentResult
{
    public float Reward;
    public Neuron[][] Neirons;
}

public enum MutationsTypes
{
    ExactlySame,LittleMutation,MidMutation,StrongMutation,AllTimeBest
}

public class GenerationManager : MonoBehaviour
{

    [SerializeField] int _CurrentGeneration = 0;
    [SerializeField] SettingTheNetwork settingTheNetwork;
    [SerializeField]int _CountOfAliveAgents = 0;
    [SerializeField] int _AgentsPerGeneration = 50;
    [SerializeField] private GameObject _AgentPrefab;

    [SerializeField] SavingSystem savingSystem;

    public static GenerationManager Instance;

    public GameObject Finish;
    public GameObject Dummy;

    public List<AgentResult> results = new List<AgentResult>();
    public List<AIBrain> Agents = new List<AIBrain>();

    public AgentResult AllTimeBest;

    public bool TestModeForNextGen;
    bool isRunning;

    public GameObject AgentPrefab => _AgentPrefab;
    public int CurrentGeneration => _CurrentGeneration;

    void Awake()
    {
        Instance = this;
    }

    // Load button: continue from the save that matches the current network settings.
    public void LoadSaving()
    {
        AgentResult loaded = savingSystem.LoadAllTimeBest(out int savedGeneration);

        if (loaded == null)
        {
            // No save for this network shape: train from scratch instead of crashing on results[0].
            Debug.Log("Starting a new training run.");
            _CurrentGeneration = 0;
            StartNewGeneration();
            return;
        }

        AllTimeBest = loaded;
        _CurrentGeneration = Mathf.Max(1, savedGeneration);
        results.Clear();
        results.Add(loaded);
        UIManager.Instance.SetBestResult(AllTimeBest.Reward);
        StartNewGeneration();
    }

    // Stop button: end the run completely and go back to the menu.
    public void Stop()
    {
        // First, so no death below (or later this frame) can start a new generation.
        isRunning = false;
        TestModeForNextGen = false;

        // Remove the agents directly instead of calling Died(),
        // so they don't report results into a run that is being reset.
        foreach (AIBrain agent in Agents)
        {
            if (agent == null) continue;          // already destroyed
            agent.gameObject.SetActive(false);    // stop physics and scripts right now
            Destroy(agent.gameObject);
        }

        Agents.Clear();
        results.Clear();
        _CountOfAliveAgents = 0;
        AllTimeBest = null;
        _CurrentGeneration = 0;

        UIManager.Instance.SetBestResult(0);
        UpdateUi();
        UIManager.Instance.OpenMenu();
    }

    public void StartNewGeneration()
    {   
        isRunning = true;
        for(int i = 0; i < _AgentsPerGeneration; i++)
        {
             GameObject newAgent = SpawnAgent();
             AIBrain brain = newAgent.GetComponent<AIBrain>();
             MutationsTypes typeOfMutation = MutationsTypes.ExactlySame;
           
            if(i >= 35 || _CurrentGeneration == 0)
            {
              brain.SetRandomNeurons();
            }
            else
            {
              typeOfMutation =  GetMutationsTypeByID(i);
              brain.SetNeurons(GetAmountByMutation(typeOfMutation),typeOfMutation == MutationsTypes.AllTimeBest ? AllTimeBest.Neirons : results[0].Neirons);
            }

            if(i == 1)
            {
              SetAgentForVizualization(brain);
              brain.DebugData = true;
            }

            newAgent.name = "Agent_" + _CurrentGeneration + "_" + i + "_" + GetMutationName(typeOfMutation);
        }

        _CurrentGeneration++;
        results.Clear();
        UpdateUi();
    }

    GameObject SpawnAgent()
    {
        _CountOfAliveAgents++;
        GameObject agent = Instantiate(_AgentPrefab, transform.position, Quaternion.identity);
        Agents.Add(agent.GetComponent<AIBrain>());
        return agent;
    }

    void SetAgentForVizualization(AIBrain brain)
    {
        settingTheNetwork.SetBrainForVisualization(brain,brain._InputsControl);
    }

    void StartTestMode()
    {
            GameObject newAgent = SpawnAgent();
            AIBrain brain = newAgent.GetComponent<AIBrain>();
            brain.DebugData = true;
            brain.SetNeurons(GetAmountByMutation(MutationsTypes.ExactlySame),AllTimeBest.Neirons);

            SetAgentForVizualization(brain);

            TestModeForNextGen = false;
    }

   float GetAmountByMutation(MutationsTypes type) => type switch
    {
    MutationsTypes.ExactlySame => 0f,
    MutationsTypes.LittleMutation => 0.05f,
    MutationsTypes.MidMutation => 0.1f,
    MutationsTypes.StrongMutation => 0.15f,
    MutationsTypes.AllTimeBest => 0f,
    _ => 0f
    };

    string GetMutationName(MutationsTypes type) => type switch
    {
         MutationsTypes.ExactlySame => "PreviusLeader",
         MutationsTypes.LittleMutation => "LittleMut",
         MutationsTypes.MidMutation => "MidMut",
         MutationsTypes.StrongMutation => "StrongMut",
         MutationsTypes.AllTimeBest => "AllTimeBest",
         _ => "Null"
    };

    MutationsTypes GetMutationsTypeByID(int i)
    {
       MutationsTypes type = MutationsTypes.AllTimeBest;

       type = i < 3 ? MutationsTypes.AllTimeBest :
        i < 5 ? MutationsTypes.ExactlySame :
        i < 15 ? MutationsTypes.LittleMutation : 
        i < 25 ? MutationsTypes.MidMutation : 
        i < 35 ? MutationsTypes.StrongMutation : 
        MutationsTypes.ExactlySame;

        return type;
    }

    public void GenIsOver()
    {
       SortResults();

       if (AllTimeBest == null || AllTimeBest.Neirons == null || results[0].Reward > AllTimeBest.Reward)
           AllTimeBest = results[0];
        
       if(TestModeForNextGen)
        {
            StartTestMode();
            return;
        }

        UIManager.Instance.SetBestResult(AllTimeBest.Reward);

        if(!isRunning) return;
        StartNewGeneration();
    }

    void SortResults()
    {
        results.Sort((a, b) => b.Reward.CompareTo(a.Reward));
    }

    public void AgentDied(float reward,AIBrain brain)
    {
        Agents.Remove(brain);

        // After Stop(), ignore late deaths from the old run.
        if (!isRunning) return;

        results.Add( new AgentResult{Reward = reward, Neirons =  GetNeironsFromBrain(brain)});
        _CountOfAliveAgents--;

        if(_CountOfAliveAgents <= 0)
        {
           GenIsOver();  
        }
    }

    public Neuron[][] GetNeironsFromBrain(AIBrain brain)
    {
        // Use the brain's real size, not the settings asset: the sliders may have changed mid-run.
        Neuron[][] CopyNeirons = new Neuron[brain._Neurons.Length][];

        for(int i = 0; i < brain._Neurons.Length; i++)
        {
            CopyNeirons[i] = new Neuron[brain._Neurons[i].Length];

            for (int j = 0; j < brain._Neurons[i].Length; j++)
            {
                CopyNeirons[i][j] = brain._Neurons[i][j].Clone();
            }
        }

        return CopyNeirons;
    }

    void UpdateUi()
    {
        UIManager.Instance.SetGenNumber(_CurrentGeneration);
    }
}
