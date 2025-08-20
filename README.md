# **GameAssetAddressableBuilder 1.0**

## **Overview**
This tool **builds Addressable assets** from original assets to make your game **more dynamic and less heavy**.

---

## **Step 1: Run the tool**
Select **"Addressables" -> "BuildFromFolder"**:

<img width="999" height="665" alt="Step1" src="https://github.com/user-attachments/assets/8c46c631-f7ae-4d6a-b495-9751a9f3c45a" />

---

## **Step 2: Set up your output**
<img width="398" height="622" alt="Step2" src="https://github.com/user-attachments/assets/025760e6-858f-41d3-8c80-1ba2593078dd" />

- **Choose the asset folder** – works for any kind of asset (**Sprite, Audio, etc.**)  
- **Choose the platform** you want to build for  

---

## **Step 3: Build**
When you click **"Build Addressables"**, it will:

- **Build AssetBundle files**  
- Mark **keys using the asset name** (for Addressable system)  

**Group of Addressable assets** (container for asset links) is named based on **folder name + platform**, like this:

<img width="832" height="473" alt="Step3" src="https://github.com/user-attachments/assets/86fc7abe-4c0d-4686-a1a7-c2aa95edc0a3" />

Check them in **Window -> Asset Management -> Addressables -> Groups**

---

## **How to use Addressable Assets**

**Way 1: Original AssetBundle load**

<img width="763" height="491" alt="AssetBundle" src="https://github.com/user-attachments/assets/547a84ff-4f51-487c-99e3-90fae25c942b" />

**Way 2: Addressable System**

<img width="690" height="415" alt="Addressable" src="https://github.com/user-attachments/assets/3071e30e-e019-402c-ab57-f80b19539f30" />

> Addressables also support **other ways to load assets** — check the official documentation.

---

## **Notice**
- If you **build Addressable assets in another project**, Addressables manage assets using **internal links**, so you may need to **copy certain files** to make them work.  
- You can still use the **original AssetBundle load** for exported assets — **no additional setup needed in other projects**.

---

## **Tips**
- Use **consistent folder names** for easy Addressable group naming.  
- Always **check the Addressables Groups window** after building.  
- Supports **any asset type**: Sprite, Audio, Prefab, etc.
