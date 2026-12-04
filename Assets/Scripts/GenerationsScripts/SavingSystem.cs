using UnityEngine;
using System;
using System.IO;

[Serializable] public class SavedNeuron  { public float[] weights; public float bias; }
[Serializable] public class SavedLayer   { public SavedNeuron[] neurons; }
[Serializable] public class SavedNetwork
{
    public float reward;
    public int generation;
    public int inputCount;      // how many inputs the first layer expects
    public int[] layout;        // neurons per layer, e.g. [16, 16, 13]
    public SavedLayer[] layers; // replaces Neuron[][]
}

// Every network shape gets its own file, e.g. best_30in_16x16x13.json,
// so changing the network settings never overwrites or breaks another shape's save.
public class SavingSystem : MonoBehaviour
{
    [SerializeField] NetworkData networkData;

    // ---------- file names ----------

    static string GetPath(int inputCount, int[] layout)
    {
        string shape = inputCount + "in_" + string.Join("x", layout);
        return Path.Combine(Application.persistentDataPath, "best_" + shape + ".json");
    }

    // The shape the game will build with the current settings (same rules as AIBrain.SetRandomNeurons).
    void GetCurrentShape(out int inputCount, out int[] layout)
    {
        int bodyParts = GenerationManager.Instance.AgentPrefab.GetComponent<BodyPartsContainer>()._BodyParts.Length;

        inputCount = InputsControl.GetInputCount(bodyParts);
        layout = (int[])networkData.NeironsPerLayer.Clone();
        layout[layout.Length - 1] = bodyParts;   // last layer = one output per joint
    }

    public string GetCurrentPath()
    {
        GetCurrentShape(out int inputCount, out int[] layout);
        return GetPath(inputCount, layout);
    }

    public bool HasSaveForCurrentSettings() => File.Exists(GetCurrentPath());

    // ---------- save ----------

    // Called by the Save button.
    public void SaveAllTimeBest()
    {
        GenerationManager gm = GenerationManager.Instance;
        Save(gm.AllTimeBest, gm.CurrentGeneration);
    }

    public void Save(AgentResult best, int generation)
    {
        if (best == null || best.Neirons == null)
        {
            Debug.LogWarning("Nothing to save yet: no generation has finished.");
            return;
        }

        // Sizes come from the brain itself, not from the sliders,
        // so the file always describes the network that is really in it.
        Neuron[][] source = best.Neirons;

        SavedNetwork savedNetwork = new SavedNetwork
        {
            reward = best.Reward,
            generation = generation,
            inputCount = source[0][0]._Weights.Length,
            layout = new int[source.Length],
            layers = new SavedLayer[source.Length]
        };

        for (int i = 0; i < source.Length; i++)
        {
            savedNetwork.layout[i] = source[i].Length;
            savedNetwork.layers[i] = new SavedLayer { neurons = new SavedNeuron[source[i].Length] };

            for (int j = 0; j < source[i].Length; j++)
            {
                savedNetwork.layers[i].neurons[j] = new SavedNeuron
                {
                    bias = source[i][j]._Bias,
                    weights = (float[])source[i][j]._Weights.Clone()
                };
            }
        }

        string path = GetPath(savedNetwork.inputCount, savedNetwork.layout);
        File.WriteAllText(path, JsonUtility.ToJson(savedNetwork, true));
        Debug.Log("Saved best brain (reward " + best.Reward + ", gen " + generation + ") to " + path);
    }

    // ---------- load ----------

    // Loads the save that matches the current network settings, or returns null if there is none.
    public AgentResult LoadAllTimeBest() => LoadAllTimeBest(out _);

    public AgentResult LoadAllTimeBest(out int generation)
    {
        generation = 0;
        GetCurrentShape(out int inputCount, out int[] layout);
        string path = GetPath(inputCount, layout);

        // Older versions saved everything to one file; still read it if it fits this shape.
        // The next save writes it under the new per-shape name.
        string legacyPath = Path.Combine(Application.persistentDataPath, "best_brain.json");
        if (!File.Exists(path) && File.Exists(legacyPath))
            path = legacyPath;

        if (!File.Exists(path))
        {
            Debug.Log("No save for this network shape: " + Path.GetFileName(path));
            return null;
        }

        SavedNetwork loadedNetwork = JsonUtility.FromJson<SavedNetwork>(File.ReadAllText(path));

        if (!Fits(loadedNetwork, inputCount, layout))
        {
            Debug.LogWarning("Save file doesn't match the current network, ignoring it: " + path);
            return null;
        }

        Neuron[][] loadedNeurons = new Neuron[loadedNetwork.layers.Length][];

        for (int i = 0; i < loadedNetwork.layers.Length; i++)
        {
            SavedNeuron[] layer = loadedNetwork.layers[i].neurons;
            loadedNeurons[i] = new Neuron[layer.Length];

            for (int j = 0; j < layer.Length; j++)
            {
                loadedNeurons[i][j] = new Neuron
                {
                    _Bias = layer[j].bias,
                    _Weights = (float[])layer[j].weights.Clone()
                };
            }
        }

        generation = loadedNetwork.generation;
        Debug.Log("Loaded best brain (reward " + loadedNetwork.reward + ", gen " + generation + ") from " + path);
        return new AgentResult { Neirons = loadedNeurons, Reward = loadedNetwork.reward };
    }

    // Checks every layer and every weight array, so a broken or edited file can't crash the brain.
    static bool Fits(SavedNetwork net, int inputCount, int[] layout)
    {
        if (net == null || net.layers == null || net.layers.Length != layout.Length) return false;

        for (int i = 0; i < layout.Length; i++)
        {
            SavedNeuron[] neurons = net.layers[i]?.neurons;
            if (neurons == null || neurons.Length != layout[i]) return false;

            int expectedWeights = (i == 0) ? inputCount : layout[i - 1];
            foreach (SavedNeuron n in neurons)
                if (n == null || n.weights == null || n.weights.Length != expectedWeights) return false;
        }

        return true;
    }

    // ---------- delete ----------

    // Deletes only the save for the current network shape; other shapes are kept.
    public void DeleteData()
    {
        string path = GetCurrentPath();
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log("Deleted save " + path);
        }
    }

    public void DeleteAllData()
    {
        foreach (string file in Directory.GetFiles(Application.persistentDataPath, "best_*.json"))
            File.Delete(file);
        Debug.Log("Deleted all saves in " + Application.persistentDataPath);
    }
}
