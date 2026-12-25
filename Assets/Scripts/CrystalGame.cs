using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class CrystalGame : MonoBehaviour
{
    Camera view;
    GameObject player, gate;
    readonly List<GameObject> gems = new List<GameObject>();
    int score;
    bool playing, won, ortho;
    float elapsed;
    Material stone, gold, cyan, dark;
    Animator explorerAnimator;
    Animation gateAnimation;
    AudioSource audioSource;
    AudioClip chime;
    Material Make(Color c, float metallic=0, float emission=0)
    {
        var m = new Material(Shader.Find("Standard"));
        m.color=c; m.SetFloat("_Metallic",metallic); m.SetFloat("_Glossiness",0.65f);
        if(emission>0){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*emission);}
        return m;
    }
    GameObject Shape(PrimitiveType type, string label, Vector3 pos, Vector3 scale, Material mat, Transform parent=null)
    {
        var o=GameObject.CreatePrimitive(type); o.name=label;
        if(parent) o.transform.SetParent(parent,false);
        o.transform.localPosition=pos; o.transform.localScale=scale;
        o.GetComponent<Renderer>().sharedMaterial=mat; return o;
    }
    void Start()
    {
        stone=Make(new Color(.12f,.22f,.29f));
        stone.shader=Shader.Find("Collector/BlinnPhong"); gold=Make(new Color(.95f,.58f,.15f),.7f);
        gold.EnableKeyword("_NORMALMAP");gold.SetTexture("_BumpMap",MakeNormal());
        gold.SetTexture("_MetallicGlossMap",MakeMetal());gold.EnableKeyword("_METALLICGLOSSMAP");
        var brassTexture=Resources.Load<Texture2D>("Textures/PedestalAlbedo");
        if(brassTexture){gold.mainTexture=brassTexture;gold.color=Color.white;}
        cyan=Make(new Color(.08f,.9f,.85f),.35f,1.2f);cyan.shader=Shader.Find("Collector/CrystalRim");cyan.color=new Color(.08f,.9f,.85f); dark=Make(new Color(.035f,.07f,.12f));
        RenderSettings.ambientLight=new Color(.45f,.54f,.65f);
        RenderSettings.skybox=null;
        view=Camera.main;
        if(!view){var cam=new GameObject("Main Camera");cam.tag="MainCamera";view=cam.AddComponent<Camera>();cam.AddComponent<AudioListener>();}
        view.enabled=true;view.cullingMask=~0;view.targetDisplay=0;
        view.rect=new Rect(0,0,1,1);view.nearClipPlane=.1f;view.farClipPlane=150;
        QualitySettings.shadows=ShadowQuality.All;
        QualitySettings.shadowDistance=40;
        QualitySettings.shadowProjection=ShadowProjection.StableFit;
        var sky=new Material(Shader.Find("Skybox/Procedural"));
        sky.SetColor("_SkyTint",new Color(.23f,.43f,.65f));
        sky.SetFloat("_Exposure",.8f);sky.SetFloat("_SunSize",.025f);
        RenderSettings.skybox=sky;
        view.clearFlags=CameraClearFlags.Skybox;view.backgroundColor=new Color(.055f,.1f,.17f);
        view.fieldOfView=55;view.orthographicSize=10;
        var sun=new GameObject("Sun"); var l=sun.AddComponent<Light>();l.type=LightType.Directional;l.intensity=1.1f;
        sun.transform.rotation=Quaternion.Euler(48,-35,0);l.shadows=LightShadows.Soft;
        l.shadowBias=.04f;l.shadowNormalBias=.3f;
        var point=new GameObject("Crystal glow");point.transform.position=new Vector3(0,3,0);
        var pl=point.AddComponent<Light>();pl.type=LightType.Point;pl.color=Color.cyan;pl.range=9;pl.intensity=3;
        var spot=new GameObject("Gate spotlight");spot.transform.position=new Vector3(0,6,7);
        spot.transform.rotation=Quaternion.Euler(75,180,0);var sl=spot.AddComponent<Light>();sl.type=LightType.Spot;sl.intensity=6;sl.range=12;
        BuildFloor();
        var streamMat=new Material(Shader.Find("Collector/Flow"));
        streamMat.mainTexture=stone.mainTexture;streamMat.color=new Color(.15f,.85f,1);streamMat.mainTextureScale=new Vector2(1,8);
        Shape(PrimitiveType.Cube,"Flow channel",new Vector3(0,.015f,0),new Vector3(.55f,.025f,17),streamMat);
        for(int i=-4;i<=4;i++){
            if(i==0)continue;
            Shape(PrimitiveType.Cube,"Boundary",new Vector3(i*2, .35f,-9),new Vector3(1.9f,.7f,.6f),stone);
        }
        gate=new GameObject("Exit gate");
        gate.transform.position=new Vector3(0,0,8);
        Shape(PrimitiveType.Cube,"Left pillar",new Vector3(-1.6f,1.7f,0),new Vector3(.5f,3.4f,.6f),gold,gate.transform);
        Shape(PrimitiveType.Cube,"Right pillar",new Vector3(1.6f,1.7f,0),new Vector3(.5f,3.4f,.6f),gold,gate.transform);
        Shape(PrimitiveType.Cube,"Lintel",new Vector3(0,3.4f,0),new Vector3(3.7f,.5f,.6f),gold,gate.transform);
        var positions=new[]{new Vector3(-5,1.2f,-4),new Vector3(4,1.2f,-3),new Vector3(-4,1.2f,2),new Vector3(4,1.2f,4),new Vector3(0,1.2f,3)};
        foreach(var p in positions){
            var model=Resources.Load<GameObject>("Models/Pedestal");
            if(model){
                var baseObj=Instantiate(model,new Vector3(p.x,.15f,p.z),Quaternion.Euler(90,0,0));
                FitPedestal(baseObj,new Vector3(p.x,.15f,p.z));
                foreach(var renderer in baseObj.GetComponentsInChildren<Renderer>()) renderer.sharedMaterial=gold;
            }
            else Shape(PrimitiveType.Cylinder,"Pedestal",new Vector3(p.x,.15f,p.z),new Vector3(1.2f,.15f,1.2f),gold);
            var g=Shape(PrimitiveType.Capsule,"Crystal",p,new Vector3(.55f,1,.55f),cyan);
            g.GetComponent<MeshFilter>().sharedMesh=CrystalMesh();
            Destroy(g.GetComponent<Collider>());g.AddComponent<BoxCollider>();gems.Add(g);
        }
        player=new GameObject("Explorer");
        var explorerModel=Resources.Load<GameObject>("Models/Explorer");
        if(explorerModel){
            var skin=Instantiate(explorerModel,player.transform);
            skin.transform.localPosition=new Vector3(0,-.85f,0);
            var controller=Resources.Load<RuntimeAnimatorController>("Models/SkinnedExplorer");
            explorerAnimator=skin.GetComponent<Animator>();
            if(!explorerAnimator) explorerAnimator=skin.AddComponent<Animator>();
            if(controller) explorerAnimator.runtimeAnimatorController=controller;
            explorerAnimator.applyRootMotion=false;
        } else {
        var body=Shape(PrimitiveType.Capsule,"Body",Vector3.zero,new Vector3(.65f,.85f,.65f),gold,player.transform);
        Destroy(body.GetComponent<Collider>());
        var head=Shape(PrimitiveType.Sphere,"Visor",new Vector3(0,.65f,0),Vector3.one*.42f,cyan,player.transform);
        Destroy(head.GetComponent<Collider>());
        foreach(int side in new[]{-1,1}){
            var arm=new GameObject(side<0?"LeftArm":"RightArm");
            arm.transform.SetParent(player.transform,false);arm.transform.localPosition=new Vector3(side*.43f,.28f,0);
            var limb=Shape(PrimitiveType.Capsule,"Arm",new Vector3(0,-.3f,0),new Vector3(.19f,.32f,.19f),gold,arm.transform);
            Destroy(limb.GetComponent<Collider>());
        }
        var controller=Resources.Load<RuntimeAnimatorController>("Animation/Explorer");
        if(controller){explorerAnimator=player.AddComponent<Animator>();explorerAnimator.runtimeAnimatorController=controller;explorerAnimator.applyRootMotion=false;}
        }
        var panel=Shape(PrimitiveType.Cube,"Gate panel",new Vector3(0,1.5f,0),new Vector3(2.6f,3,.15f),cyan,gate.transform);
        Destroy(panel.GetComponent<Collider>());
        var clip=Resources.Load<AnimationClip>("Animation/GateOpen");
        if(clip){gateAnimation=panel.AddComponent<Animation>();gateAnimation.AddClip(clip,clip.name);}
        else panel.SetActive(false);
        player.transform.position=new Vector3(0,.85f,-7);
        var rb=player.AddComponent<Rigidbody>();rb.isKinematic=true;rb.useGravity=false;
        player.AddComponent<CapsuleCollider>();
        gameObject.AddComponent<OrbitGuide>().Initialize(cyan);
        var probe=new GameObject("Arena reflection");probe.transform.position=new Vector3(0,2,0);
        var reflection=probe.AddComponent<ReflectionProbe>();reflection.mode=UnityEngine.Rendering.ReflectionProbeMode.Realtime;reflection.refreshMode=UnityEngine.Rendering.ReflectionProbeRefreshMode.OnAwake;reflection.size=new Vector3(22,10,22);
        QualitySettings.antiAliasing=4;
        for(int i=0;i<3;i++){
            var mote=Shape(PrimitiveType.Sphere,"Physics mote",new Vector3(-1+i,4+i,6),Vector3.one*.18f,cyan);
            mote.AddComponent<Rigidbody>();mote.AddComponent<PhysicsMote>();
        }
        audioSource=gameObject.AddComponent<AudioSource>();
        int rate=22050; float[] samples=new float[rate/5];
        for(int i=0;i<samples.Length;i++) samples[i]=Mathf.Sin(2*Mathf.PI*740*i/rate)*.2f*(1-i/(float)samples.Length);
        chime=AudioClip.Create("Collect",samples.Length,1,rate,false);chime.SetData(samples,0);
    }
    Texture2D MakeNormal()
    {
        var tex=new Texture2D(32,32,TextureFormat.RGBA32,true,true);
        for(int y=0;y<32;y++)for(int x=0;x<32;x++){float n=Mathf.Sin(x*Mathf.PI/4)*.12f;tex.SetPixel(x,y,new Color(.5f+n,.5f,1,.5f+n));}
        tex.Apply();return tex;
    }
    void FitPedestal(GameObject model, Vector3 center)
    {
        var renderers=model.GetComponentsInChildren<Renderer>();
        if(renderers.Length==0)return;
        Bounds bounds=renderers[0].bounds;
        foreach(var r in renderers)bounds.Encapsulate(r.bounds);
        float diameter=Mathf.Max(bounds.size.x,bounds.size.z);
        if(diameter>0)model.transform.localScale*=2.4f/diameter;
        bounds=renderers[0].bounds;
        foreach(var r in renderers)bounds.Encapsulate(r.bounds);
        model.transform.position+=center-bounds.center;
    }
    Texture2D MakeMetal()
    {
        var tex=new Texture2D(2,2,TextureFormat.RGBA32,true,true);
        tex.SetPixels(new[]{new Color(.7f,0,0,.65f),new Color(.7f,0,0,.65f),new Color(.7f,0,0,.65f),new Color(.7f,0,0,.65f)});tex.Apply();return tex;
    }
    Mesh CrystalMesh()
    {
        var m=new Mesh();var v=new List<Vector3>();var t=new List<int>();
        for(int i=0;i<6;i++){float a=i*Mathf.PI/3,b=(i+1)*Mathf.PI/3;
            int n=v.Count;v.Add(new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)));v.Add(new Vector3(Mathf.Cos(b),0,Mathf.Sin(b)));v.Add(new Vector3(0,1,0));v.Add(new Vector3(0,-1,0));
            t.AddRange(new[]{n,n+2,n+1,n+1,n+3,n});}
        m.SetVertices(v);m.SetTriangles(t,0);m.RecalculateNormals();m.RecalculateBounds();return m;
    }
    void BuildFloor()
    {
        var mesh=new Mesh(); var v=new List<Vector3>();var uv=new List<Vector2>();var t=new List<int>();
        for(int z=0;z<=20;z++)for(int x=0;x<=20;x++){
            v.Add(new Vector3(x-10,0,z-10));uv.Add(new Vector2(x/2f,z/2f));
            if(x<20&&z<20){int n=z*21+x;t.AddRange(new[]{n,n+21,n+1,n+1,n+21,n+22});}
        }
        mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(t,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
        var f=new GameObject("Generated floor");f.AddComponent<MeshFilter>().sharedMesh=mesh;
        f.AddComponent<MeshRenderer>().sharedMaterial=stone;
        var ground=f.AddComponent<BoxCollider>();ground.center=new Vector3(0,-.1f,0);ground.size=new Vector3(20,.2f,20);
        var tex=new Texture2D(64,64);var pixels=new Color[4096];
        for(int y=0;y<64;y++)for(int x=0;x<64;x++) pixels[y*64+x]=(x<2||y<2)?new Color(.25f,.39f,.42f):new Color(.12f,.22f,.29f);
        tex.SetPixels(pixels);tex.Apply();tex.wrapMode=TextureWrapMode.Repeat;tex.filterMode=FilterMode.Trilinear;stone.mainTexture=tex;stone.color=Color.white;
    }
    void Update()
    {
        if(!player)return;
        elapsed+=Time.deltaTime;
        foreach(var g in gems)if(g && g.activeSelf){
            g.transform.rotation=Quaternion.Euler(0,elapsed*65,0);
            g.transform.localScale=new Vector3(.55f,1+Mathf.Sin(elapsed*2+g.transform.position.x)*.06f,.55f);
            var p=g.transform.position;p.y=1.25f+Mathf.Sin(elapsed*2+p.x)*.12f;g.transform.position=p;
        }
        if(CollectorInput.Press(KeyCode.C)){ortho=!ortho;view.orthographic=ortho;}
        if(!playing){if(CollectorInput.Press(KeyCode.Return)){if(won){SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);return;}playing=true;} PositionCamera();return;}
        float x=0,z=0;
        if(CollectorInput.Key(KeyCode.A)||CollectorInput.Key(KeyCode.LeftArrow))x--;
        if(CollectorInput.Key(KeyCode.D)||CollectorInput.Key(KeyCode.RightArrow))x++;
        if(CollectorInput.Key(KeyCode.W)||CollectorInput.Key(KeyCode.UpArrow))z++;
        if(CollectorInput.Key(KeyCode.S)||CollectorInput.Key(KeyCode.DownArrow))z--;
        var dir=new Vector3(x,0,z).normalized;
        if(explorerAnimator)explorerAnimator.SetFloat("Speed",dir.magnitude,.1f,Time.deltaTime);
        player.transform.position+=dir*4.5f*Time.deltaTime;
        var pos=player.transform.position;pos.x=Mathf.Clamp(pos.x,-9,9);pos.z=Mathf.Clamp(pos.z,-9,9);player.transform.position=pos;
        if(dir.sqrMagnitude>0)player.transform.rotation=Quaternion.Slerp(player.transform.rotation,Quaternion.LookRotation(dir),12*Time.deltaTime);
        foreach(var g in gems)if(g && g.activeSelf && Vector3.Distance(g.transform.position,pos)<1.15f)Collect(g);
        if(CollectorInput.Click()){
            RaycastHit hit;if(Physics.Raycast(view.ScreenPointToRay(CollectorInput.Pointer),out hit,100)){
                if(gems.Contains(hit.collider.gameObject)&&Vector3.Distance(hit.point,pos)<4)Collect(hit.collider.gameObject);
            }
        }
        if(score==gems.Count && Vector3.Distance(pos,gate.transform.position+Vector3.up*.85f)<1.5f){won=true;playing=false;}
        PositionCamera();
    }
    void Collect(GameObject g)
    {
        if(!g.activeSelf)return;g.SetActive(false);score++;audioSource.PlayOneShot(chime);
        if(score==gems.Count && gateAnimation)gateAnimation.Play("GateOpen");
        var p=new GameObject("Collection sparks");p.transform.position=g.transform.position;
        var ps=p.AddComponent<ParticleSystem>();var main=ps.main;main.startLifetime=.6f;main.startSpeed=3;main.startSize=.12f;main.startColor=Color.cyan;main.maxParticles=40;
        ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=cyan;
        var emission=ps.emission;emission.rateOverTime=0;ps.Emit(25);Destroy(p,1.5f);
    }
    void PositionCamera()
    {
        view.transform.position=new Vector3(0,13,-14);
        view.transform.rotation=Quaternion.LookRotation(new Vector3(0,0,0)-view.transform.position);
    }
    void OnGUI()
    {
        GUI.color=Color.white;
        GUI.Box(new Rect(12,12,265,65),"");
        GUI.Label(new Rect(25,20,240,24),"CRYSTAL COLLECTOR");
        GUI.Label(new Rect(25,45,240,24),"Crystals  "+score+" / 5");
        if(!playing){
            float w=360,h=145;var r=new Rect((Screen.width-w)/2,(Screen.height-h)/2,w,h);GUI.Box(r,"");
            GUI.Label(new Rect(r.x+20,r.y+12,w-40,26),won?"Exit reached!":"Collect five crystals and reach the gate.");
            GUI.Label(new Rect(r.x+20,r.y+42,w-40,40),"WASD / arrows to move. C changes projection.");
            if(GUI.Button(new Rect(r.x+20,r.y+86,w-40,38),won?"Restart":"Start")){if(won)SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);else playing=true;}
        }
    }
}
