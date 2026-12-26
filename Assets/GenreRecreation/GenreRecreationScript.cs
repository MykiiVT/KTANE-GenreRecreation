using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using KModkit;
using UnityEngine;
public class GenreRecreationScript : MonoBehaviour {
	static int moduleIdCounter = 1;
	int moduleId;
	public KMAudio Audio;
	public AudioSource audioSource;
	public KMSelectable[] SettingButtons;
	public KMSelectable MasterSwitch;
	public KMSelectable[] SwitchButtons;
	public KMSelectable[] MainBackgrounds;
	public TextMesh[] SettingTexts;
	public TextMesh GenreText;
	public GameObject[] TrackTexts;
	public GameObject[] Casings;
	public KMSelectable BackButton;
	public GameObject Cursor;
	public GameObject CursorHolder;
	Vector3 TitlePosition = new Vector3(-0.0303f, 0.012f, 0.0542f);
	Vector3 GridMainPageScale = new Vector3(0.0693f, 1f, 0.0223f);
	Vector3 GridMainPagePosition = new Vector3(0.078f, -0.01f, 0377f);
	Vector3 GridSequencerPageScale = new Vector3(0.1556f, 1f, 0.116f);
	Vector3 GridSequencerPagePostition = new Vector3(0.078f, -0.01f, 0.0377f);
	bool[] SwitchButtonStates = new bool[]{true, true, true, true};
	void Awake(){
		moduleId = moduleIdCounter++;
		SettingButtons[0].OnInteract += delegate(){SettingTexts[0].text = (int.Parse(SettingTexts[0].text) > 5 ? int.Parse(SettingTexts[0].text) - 5 : 5).ToString(); return false;};
		SettingButtons[1].OnInteract += delegate(){SettingTexts[0].text = (int.Parse(SettingTexts[0].text) + 5).ToString(); return false;};
		SettingButtons[2].OnInteract += delegate(){SettingTexts[1].text = (int.Parse(SettingTexts[1].text) > 1 ? int.Parse(SettingTexts[1].text) - 1 : 1).ToString(); GenerateButtonGrids(); return false;};
		SettingButtons[3].OnInteract += delegate(){
			SettingTexts[1].text = (int.Parse(SettingTexts[1].text) < Math.Pow(2, (int)Math.Log(int.Parse(SettingTexts[2].text), 2) + 1) ? int.Parse(SettingTexts[1].text) + 1 : Math.Pow(2, (int)Math.Log(int.Parse(SettingTexts[2].text), 2) + 1)).ToString();
			GenerateButtonGrids();
			return false;};
		SettingButtons[4].OnInteract += delegate(){
			SettingTexts[0].text = int.Parse(SettingTexts[2].text) > 2 ? (5 * (int)Math.Round((float)int.Parse(SettingTexts[0].text) / 10f)).ToString() : SettingTexts[0].text;
			SettingTexts[2].text = (Math.Log(int.Parse(SettingTexts[2].text), 2) >= 2 ? Math.Pow(2, (Math.Log(int.Parse(SettingTexts[2].text), 2) - 1)) : 2).ToString();
			SettingTexts[1].text = (int.Parse(SettingTexts[1].text) > Math.Pow(2, (int)Math.Log(int.Parse(SettingTexts[2].text), 2) + 1) ? Math.Pow(2, (int)Math.Log(int.Parse(SettingTexts[2].text), 2) + 1) : int.Parse(SettingTexts[1].text)).ToString();
			GenerateButtonGrids();
			return false;};
		SettingButtons[5].OnInteract += delegate(){
			SettingTexts[0].text = int.Parse(SettingTexts[2].text) < 16 ? (2 * int.Parse(SettingTexts[0].text)).ToString() : SettingTexts[0].text;
			SettingTexts[2].text = (Math.Log(int.Parse(SettingTexts[2].text), 2) <= 3 ? Math.Pow(2, (Math.Log(int.Parse(SettingTexts[2].text), 2) + 1)) : 16).ToString();
			GenerateButtonGrids();
			return false;};
			Button.SharedMats = ButtonMats;
		//Clicking a "MainBackground" takes you to the sequencer page where you can edit that track
		for(int i = 0; i < 4; i++)
		{
			int j = i;
			MainBackgrounds[j].OnInteract += delegate(){
				Casings[0].SetActive(false);
				Casings[1].SetActive(true);
				TrackTexts[j].transform.localPosition = TitlePosition;
				TrackTexts[j].transform.localScale = new Vector3(1.25f, 1.25f, 1f);
				for(int k = 0; k < 4; k++)
				{
					ButtonHolders[k].SetActive(j == k);
					TrackTexts[k].SetActive(j == k);
				}
				ButtonHolders[j].transform.localScale = GridSequencerPageScale;
				ButtonHolders[j].transform.localPosition = GridSequencerPagePostition;
				//Add all the buttons in the relevant button grid to the module's KMSelectable children to make them interactable
				foreach(List<Button> row in ButtonGrids[j])
				{
					List<Button> nullLessRow = row.Where(x => x.gameObject != null).ToList<Button>();
					ModuleSelectable.Children = ModuleSelectable.Children.Concat(nullLessRow.Select(x => x.gameObject.GetComponent<KMSelectable>())).ToArray();
				}
				ModuleSelectable.UpdateChildrenProperly();
				CursorHolder.transform.localPosition = new Vector3(0.078f, -0.01f, 0.035f);
				CursorHolder.transform.localScale = GridSequencerPageScale;
				return false;
			};
			SwitchButtons[j].OnInteract += delegate(){
				if(playCoroutine != null)
				{
					SwitchButtonStates[j] = !SwitchButtonStates[j];
					Cursors[j].SetActive(SwitchButtonStates[j]);
					SwitchButtons[j].transform.Find("SwitchIcon").gameObject.GetComponent<Renderer>().sharedMaterial = SwitchButtonStates[j] ? IconMats[1] : IconMats[0];
				}
				return false;
			};
		}
		//Appears on the sequencer page and takes user back to main page
		BackButton.OnInteract += delegate(){
			Casings[0].SetActive(true);
			Casings[1].SetActive(false);
			float[] TextXScale = new float[]{1f, 0.7375f, 1f, 0.8375f};
			int ChildrenIndex = -1;
			for(int i = 0; i < 4; i++)
			{
				if(ButtonHolders[i].activeSelf)
				{
					ChildrenIndex = i;
				}
			}
			//Remove buttons from the module's KMSelectable children so that they're not interactable while on the main page
			ModuleSelectable.Children = ModuleSelectable.Children.Where(x => !x.name.Contains("SequencerButton")).ToArray();
			ModuleSelectable.UpdateChildrenProperly();
			for(int i = 0; i < 4; i++)
			{
				ButtonHolders[i].SetActive(true);
				ButtonHolders[i].transform.localPosition = new Vector3(0.0744f, -0.01f, 0.0348f - (i * 0.0281f));
				TrackTexts[i].SetActive(true);
				TrackTexts[i].transform.localPosition = new Vector3(-0.0215f, 0.012f, 0.0236f - (i * 0.0281f));
				TrackTexts[i].transform.localScale = new Vector3(TextXScale[i], 1.25f, 1f);
				ButtonHolders[i].transform.localScale = GridMainPageScale;
			}
			CursorHolder.transform.localPosition = new Vector3(0.0744f, -0.01f, 0.035f);
			CursorHolder.transform.localScale = new Vector3(GridMainPageScale.x, GridMainPageScale.y, 0.11f);
			return false;
		};
		MasterSwitch.OnInteract += delegate(){
			if(playCoroutine == null)
			{
				//Set each switch button's icon to the relevant one
				for(int i = 0; i < 4; i++)
				{
					SwitchButtons[i].transform.Find("SwitchIcon").gameObject.GetComponent<Renderer>().sharedMaterial = SwitchButtonStates[i] ? IconMats[1] : IconMats[0];
					Cursors[i].SetActive(true);
				}
				MasterSwitch.transform.Find("SwitchIcon").gameObject.GetComponent<Renderer>().material = IconMats[1];
				playCoroutine = StartCoroutine(PlayRoutine());
			}
			else
			{
				//turn each switch button's icon off
				for(int i = 0; i < 4; i++)
				{
					SwitchButtons[i].transform.Find("SwitchIcon").gameObject.GetComponent<Renderer>().sharedMaterial = IconMats[0];
					Cursors[i].SetActive(false);
				}
				MasterSwitch.transform.Find("SwitchIcon").gameObject.GetComponent<Renderer>().material = IconMats[0];
				StopCoroutine(playCoroutine);
				playCoroutine = null;
			}
			return false;
		};
		selectedSounds = new AudioClip[][]{LeadPianoSounds, ChordsPianoSounds, BassPianoSounds, AcouDrumsSounds};
	}
	KMSelectable ModuleSelectable;
	public GameObject SequencerButton;
	public GameObject[] ButtonHolders;
	public Material[] ButtonMats;
	public Material[] IconMats;
	public AudioClip[] TrumpetSounds;
	public AudioClip[] VocalistSounds;
	public AudioClip[] CleanGuitSounds;
	public AudioClip[] LeadPianoSounds;
	public AudioClip[] ClarinetSounds;
	public AudioClip[] OrganSounds;
	public AudioClip[] DistGuitSounds;
	public AudioClip[] ChordsPianoSounds;
	public AudioClip[] BassGuitSounds;
	public AudioClip[] UprightSounds;
	public AudioClip[] BassPianoSounds;
	public AudioClip[]AcouDrumsSounds;
	public AudioClip[] ElecDrumsSounds;
	AudioClip[][] selectedSounds;
	Coroutine playCoroutine;
	public class Button {
		public static Material[] SharedMats;
		public GameObject gameObject;
		public AudioClip sound;
		private bool _state = false;
		public bool state{
			get
			{return _state;}
			set
			{
				_state = value;
				Debug.Log(gameObject.name);
				gameObject.GetComponent<Renderer>().material = SharedMats[value ? 1 : 0];
			}
		}
	}
	GameObject[] Cursors = new GameObject[4];
	void Start () {
		ModuleSelectable = GetComponent<KMSelectable>();
		for(int i = 0; i < 4; i++)
		{
			ButtonGrids[i] = new List<List<Button>>();
			ButtonHolders[i].transform.localPosition = new Vector3(0.0744f, -0.01f, 0.0348f - (i * 0.0281f));
			ButtonHolders[i].transform.localScale = GridMainPageScale;
			Cursors[i] = Instantiate(Cursor, ButtonHolders[i].transform);
			Cursors[i].SetActive(false);
		}
		CursorHolder.transform.localPosition = new Vector3(0.0744f, -0.01f, 0.035f);
		CursorHolder.transform.localScale = new Vector3(GridMainPageScale.x, GridMainPageScale.y, 0.11f);
		GenerateButtonGrids();
	}
	string buttonSpacing;
	float Hsteps;
	List<List<Button>>[] ButtonGrids = new List<List<Button>>[4];
	void GenerateButtonGrid(int RowCount, int parent)
	{
		buttonSpacing = "";
		if(int.Parse(SettingTexts[2].text) == 2)
		{
			buttonSpacing = "bbbb bbbb";
			for(int i = 1; i < int.Parse(SettingTexts[1].text); i++)
			{
				buttonSpacing += " bbbb bbbb";
			}
		}
		else if(int.Parse(SettingTexts[2].text) == 4)
		{
			buttonSpacing = "bbbb";
			for(int i = 1; i < int.Parse(SettingTexts[1].text); i++)
			{
				buttonSpacing += " bbbb";
			}
		}
		else if(int.Parse(SettingTexts[2].text) == 8)
		{
			if(int.Parse(SettingTexts[1].text) % 3 == 0)
			{
				buttonSpacing = "bbb";
				for(int i = 1; i < (int)(int.Parse(SettingTexts[1].text) / 3); i++)
				{
					buttonSpacing += " bbb";
				}
			}
			else
			{
				buttonSpacing = "bb";
				for(int i = 1; i < int.Parse(SettingTexts[1].text); i++)
				{
					buttonSpacing += " bb";
				}
			}
		}
		else
		{
			if(int.Parse(SettingTexts[1].text) % 3 == 0)
			{
				buttonSpacing = "bbb";
				for(int i = 1; i < (int)(int.Parse(SettingTexts[1].text) / 3); i++)
				{
					buttonSpacing += " bbb";
				}
			}
			else if (int.Parse(SettingTexts[1].text) % 2 == 0)
			{
				buttonSpacing = "bb";
				for(int i = 1; i < (int)(int.Parse(SettingTexts[1].text) / 2); i++)
				{
					buttonSpacing += " bb";
				}
			}
			else
			{
				for(int i = 0; i < int.Parse(SettingTexts[1].text); i++)
				{
					buttonSpacing += "b";
				}
			}
		}

		//Work out how many horizontal "steps" are needed for the button grid; a button takes up 4 steps, a space takes 1
		Hsteps = (4 * buttonSpacing.Count(c => c == 'b'))+(buttonSpacing.Count(c => c == ' '));
		Debug.Log($"There are {Hsteps} horizontal steps.");
		foreach(List<Button> list in ButtonGrids[parent])
		{
			foreach(Button button in list)
			{
				//So that the module selectable's children list doesn't become overwhelmed with missing gameobjects
				if(button.gameObject != null)
				{
					ModuleSelectable.Children = ModuleSelectable.Children.Where(x => x != button.gameObject.GetComponent<KMSelectable>()).ToArray();
				}
				Destroy(button.gameObject);
			}
		}
		ModuleSelectable.UpdateChildrenProperly();
		//Populate each row in the grid with appropriately-spaced buttons
		for(int j = 0; j < RowCount; j++)
		{
			List<Button> ButtonList;
			if(j < ButtonGrids[parent].Count)
			{
				ButtonList = ButtonGrids[parent][j];
			}
			else
			{
				ButtonList = new List<Button>();
				ButtonGrids[parent].Add(ButtonList);
			}
			int place = 0;
			//Place in buttonList
			int buttonListPlace = 0;
			for(int i = 0; i < Hsteps;)
			{
				if(buttonSpacing[place] != 'b' && buttonSpacing[place] != ' ')
				{
					Debug.Log($"buttonSpacing string contains unexpected character {buttonSpacing[i]}. Aborting button grid generation.");
					return;
				}
				else if(buttonSpacing[place] == 'b')
				{
					GameObject currentButton = Instantiate(SequencerButton, ButtonHolders[parent].transform);
					currentButton.GetComponent<KMSelectable>().Parent = ModuleSelectable;
					//Give the button objects in ButtonList the new gameObjects
					//Done this way so that changing the time signature doesn't delete any inputted music because the "state" field in each button object stores it
					if(buttonListPlace < ButtonList.Count)
					{
						ButtonList[buttonListPlace].gameObject = currentButton;
						ButtonList[buttonListPlace].sound = selectedSounds[parent][j];
					}
					else
					{
						ButtonList.Add(new Button{gameObject = currentButton, sound = selectedSounds[parent][j]});
					}
					currentButton.transform.localPosition = new Vector3(1f - ((float)(i + 2)/(float)Hsteps), 0.01f, 1f - ((float)j + 0.5f)/(float)RowCount);
					currentButton.transform.localScale = new Vector3(70f/Hsteps, 1, 17f/RowCount);
					
					Button ButtonObj = ButtonList[buttonListPlace < ButtonList.Count ? buttonListPlace : ButtonList.Count - 1];

					currentButton.GetComponent<KMSelectable>().OnInteract += delegate(){
						if(!ButtonObj.state)
						{
							Audio.PlaySoundAtTransform(ButtonObj.sound.name, ModuleSelectable.transform);
						}
						ButtonObj.state = !ButtonObj.state;
						Debug.Log($"The button states are {String.Join(", ", ButtonList.Where((a, b) => b < buttonSpacing.Count(c => c == 'b')).Select(x => x.state.ToString()).ToArray())}");
						return false;
					};
					currentButton.GetComponent<Renderer>().material = ButtonMats[ButtonObj.state ? 1 : 0];
					i += 4;
					place++;
					buttonListPlace++;
				}
				else
				{

					i += 1;
					place++;
				}
			}
		}
		
		Debug.Log($"There are {ButtonGrids[parent].Count} rows.");
	}
	void GenerateButtonGrids()
	{
		GenerateButtonGrid(18, 0);
		GenerateButtonGrid(18, 1);
		GenerateButtonGrid(18, 2);
		GenerateButtonGrid(9, 3);
	}
	IEnumerator PlayRoutine()
	{
		while(true)
		{
			//How many characters along the buttonSpacing string the cursor is
			int currentIndex = 0;
			List<AudioClip> soundsToPlay = new List<AudioClip>();
			for(int i = 0; i < 4; i++)
			{
				Cursors[i].transform.localPosition = new Vector3(1 - (2 / Hsteps), 0.0218f, 0.5f);
				Cursors[i].transform.localScale = new Vector3(0.4f / Hsteps, 1f, 0.1f);
				foreach(List<Button> row in ButtonGrids[i])
				{
					if(row[currentIndex].state && SwitchButtonStates[i])
					{
						soundsToPlay.Add(row[currentIndex].sound);
					}
				}
			}
			StartCoroutine(StackPlayAndDestroy(soundsToPlay));
			yield return new WaitForSeconds(
				int.Parse(SettingTexts[2].text) == 2 ? 60f / (8 * (float)int.Parse(SettingTexts[0].text)) :
				int.Parse(SettingTexts[2].text) == 4 ? 60f / (4 * (float)int.Parse(SettingTexts[0].text)) :
				int.Parse(SettingTexts[2].text) == 8 ? int.Parse(SettingTexts[1].text) % 3 == 0 ? 60f / (float)int.Parse(SettingTexts[0].text) : 60f / (2 * (float)int.Parse(SettingTexts[0].text)) :
				60f / (float)int.Parse(SettingTexts[0].text)
				);
			while(currentIndex + 1 < buttonSpacing.Length)
			{
				currentIndex++;
				if(buttonSpacing[currentIndex] == 'b')
				{
					string pastChars = buttonSpacing.Substring(0, currentIndex);
					soundsToPlay = new List<AudioClip>();
					for(int i = 0; i < 4; i++)
					{
						Cursors[i].transform.localPosition = new Vector3(1 - (((4 * pastChars.Count(c => c == 'b')) + pastChars.Count(c => c == ' ') + 2) / Hsteps), 0.0218f, 0.5f);
						Cursors[i].transform.localScale = new Vector3(0.4f / Hsteps, 1f, 0.1f);
						foreach(List<Button> row in ButtonGrids[i])
						{
							if(row[currentIndex - pastChars.Count(c => c == ' ')].state && SwitchButtonStates[i])
							{
								soundsToPlay.Add(row[currentIndex - pastChars.Count(c => c == ' ')].sound);
							}
						}
					}
					StartCoroutine(StackPlayAndDestroy(soundsToPlay));
					yield return new WaitForSeconds(
						int.Parse(SettingTexts[2].text) == 2 ? 60f / (8 * (float)int.Parse(SettingTexts[0].text)) :
						int.Parse(SettingTexts[2].text) == 4 ? 60f / (4 * (float)int.Parse(SettingTexts[0].text)) :
						int.Parse(SettingTexts[2].text) == 8 ? int.Parse(SettingTexts[1].text) % 3 == 0 ? 60f / (float)int.Parse(SettingTexts[0].text) : 60f / (2 * (float)int.Parse(SettingTexts[0].text)) :
						60f / (float)int.Parse(SettingTexts[0].text)
						);
				}
			}
		}
	}
	IEnumerator StackPlayAndDestroy(List<AudioClip> clips)
	{
		AudioClip clip = StackClips(clips);
		if(clip != null)
		{
			audioSource.PlayOneShot(clip);
			yield return new WaitForSeconds(clip.length + 0.1f);
			Destroy(clip);
		}
	}
	AudioClip StackClips(List<AudioClip> clips)
	{
		//An AudioClip can be converted neatly into an array of floats.
		//This method takes each AudioClip, turns it into a float array, then adds them all into a combined float array.
		//It then clamps the floats in the combined array to between -1 and 1 to prevent clipping before converting the combined array back into an AudioClip.
		if(clips.Count == 0)
		{
			return null;
		}
		int channels = 2;
		int longestClipLength = 0;
		//Find the number of samples in the longest clip so we know how long to make the combined array
		foreach (AudioClip clip in clips)
		{
			if(clip.samples > longestClipLength)
			{
				longestClipLength = clip.samples;
			}
		}
		//This is the float array in which we will add together each sample
		//It's longestClipLength * channels because the samples from each channel are interlaced
		float[] combinedData = new float[longestClipLength * channels];
		//Add each sample from each clip to the combined array
		foreach(AudioClip clip in clips)
		{
			//Initialise a new float array ready to receive the floats from the current AudioClip
			float[] clipData = new float[clip.samples * clip.channels];
			//Put the floats from the current AudioClip inside
			clip.GetData(clipData, 0);
			//Add each element from clipData to combinedData until we run out of clipData
			for(int i = 0; i < clipData.Length; i++)
			{
				combinedData[i] += clipData[i];
			}
		}
		//Clamp the floats between -1 and 1 to prevent clipping
		for(int i = 0; i < combinedData.Length; i++)
		{
			combinedData[i] = Mathf.Clamp(combinedData[i], -1f, 1f);
		}
		AudioClip finalClip = AudioClip.Create("CombinedAudio", longestClipLength, channels, 48000, false);
		finalClip.SetData(combinedData, 0);
		return finalClip;
	}
}
