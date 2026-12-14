
/* FUNCTION 1407705e0 FUN_1407705e0 */

void FUN_1407705e0(undefined8 param_1)

{
  int iVar1;
  longlong *plVar2;
  longlong lVar3;
  undefined8 uVar4;
  
  plVar2 = (longlong *)func_0x0001403a2ed0();
  lVar3 = (**(code **)(*plVar2 + 0x180))(plVar2);
  if (lVar3 != 0) {
    iVar1 = *(int *)(lVar3 + 8);
    lVar3 = func_0x0001403a2ed0(param_1);
    if (iVar1 == *(int *)(lVar3 + 0x948)) {
      plVar2 = (longlong *)func_0x0001403a2ea0();
      lVar3 = *plVar2;
      uVar4 = func_0x00014115c5c0(param_1,0xeb);
      (**(code **)(lVar3 + 0xa0))(plVar2,0x1414292b0,uVar4,1,0xa0ffffff,0,0);
      return;
    }
    func_0x0001403a2e80(param_1);
    FUN_140cfe690();
  }
  return;
}



/* FUNCTION 140cfe430 FUN_140cfe430 */

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_140cfe430(undefined4 param_1)

{
  undefined2 *puVar1;
  
  puVar1 = (undefined2 *)func_0x000140f74a60(6);
  if (puVar1 != (undefined2 *)0x0) {
    *puVar1 = 0x48;
    *(undefined4 *)(puVar1 + 1) = param_1;
    FUN_140e0d010(*(undefined8 *)(_DAT_141becd78 + 0x40),puVar1,6);
    func_0x000140f74a50(puVar1);
  }
  return;
}



/* FUNCTION 140cfe5c0 FUN_140cfe5c0 */

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_140cfe5c0(undefined4 param_1)

{
  undefined4 uVar1;
  undefined2 *puVar2;
  
  puVar2 = (undefined2 *)func_0x000140f74a60(6);
  if (puVar2 != (undefined2 *)0x0) {
    *puVar2 = 0x1b;
    *(undefined4 *)(puVar2 + 1) = param_1;
    FUN_140e0d010(*(undefined8 *)(_DAT_141becd78 + 0x40),puVar2,6);
    uVar1 = func_0x000140b55980();
    func_0x000140f76690(1,0x1415b64a8,uVar1,param_1);
    func_0x000140f74a50(puVar2);
  }
  return;
}



/* FUNCTION 140cfe630 FUN_140cfe630 */

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_140cfe630(undefined4 param_1)

{
  undefined2 *puVar1;
  
  puVar1 = (undefined2 *)func_0x000140f74a60(6);
  if (puVar1 != (undefined2 *)0x0) {
    *puVar1 = 0x1f;
    *(undefined4 *)(puVar1 + 1) = param_1;
    FUN_140e0d010(*(undefined8 *)(_DAT_141becd78 + 0x40),puVar1,6);
    func_0x000140f74a50(puVar1);
  }
  return;
}



/* FUNCTION 140cfe690 FUN_140cfe690 */

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_140cfe690(void)

{
  int *piVar1;
  undefined2 *puVar2;
  longlong lVar3;
  undefined8 in_R9;
  ulonglong auStackX_8 [2];
  undefined8 uVar4;
  
  puVar2 = (undefined2 *)func_0x000140f74a60(2);
  if (puVar2 == (undefined2 *)0x0) {
    return;
  }
  *puVar2 = 0x1e;
  FUN_140e0d010(*(undefined8 *)(_DAT_141becd78 + 0x40),puVar2,2);
  uVar4 = 0xfffffffffffffffe;
  auStackX_8[0] = 0x141c4f270;
  EnterCriticalSection(0x141c4f270);
  lRam0000000141c4f2a8 = lRam0000000141c4f2a8 + 1;
  if (puVar2 != (undefined2 *)0x0) {
    if ((puVar2 < puRam0000000141c4f260) ||
       ((undefined2 *)((longlong)iRam0000000141c4f298 + (longlong)puRam0000000141c4f260) <= puVar2))
    {
      func_0x000140f74a40(puVar2);
    }
    else {
      piVar1 = (int *)(puVar2 + -0xc);
      *piVar1 = -*piVar1;
      auStackX_8[0] = auStackX_8[0] & 0xffffffffffffff00;
      lVar3 = func_0x000140f7c1f0(0x141c4f260,piVar1,auStackX_8,in_R9,uVar4);
      if ((lRam0000000141c4f268 == 0) || ((char)auStackX_8[0] != '\0')) {
        lRam0000000141c4f268 = lVar3;
      }
    }
  }
  LeaveCriticalSection(0x141c4f270);
  return;
}



/* FUNCTION 140e0d010 FUN_140e0d010 */

undefined FUN_140e0d010(longlong param_1,undefined8 param_2,int param_3,undefined8 param_4)

{
  ulonglong uVar1;
  undefined2 *puVar2;
  undefined uVar3;
  undefined2 uVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined8 uVar7;
  undefined8 uStack_40;
  undefined4 uStack_38;
  undefined8 uStack_30;
  undefined auStack_28 [16];
  longlong lStack_18;
  
  uVar7 = 0xfffffffffffffffe;
  uStack_40 = 0x1415d19d0;
  uStack_30 = 0x141404ad8;
  lStack_18 = 0;
  uStack_38 = 0x22;
  lVar6 = (longlong)param_3;
  if (param_3 == 0) {
    auStack_28._0_8_ = 0;
    uVar5 = auStack_28._0_8_;
    auStack_28 = ZEXT816(0);
  }
  else {
    lStack_18 = 2;
    uVar1 = lVar6 - 1;
    while (uVar1 = uVar1 >> 1, uVar1 != 0) {
      lStack_18 = lStack_18 * 2;
    }
    auStack_28 = ZEXT816(0);
    auStack_28._8_8_ = realloc(0);
    auStack_28._0_8_ = auStack_28._8_8_;
    uVar5 = auStack_28._8_8_;
  }
  memmove(uVar5,param_2,lVar6,param_4,uVar7);
  puVar2 = (undefined2 *)auStack_28._0_8_;
  auStack_28._8_8_ = auStack_28._0_8_ + lVar6;
  if (*(char *)(param_1 + 0x4e0) != '\0') {
    uVar4 = func_0x000140df6140(*(undefined2 *)auStack_28._0_8_);
    *puVar2 = uVar4;
  }
  uVar3 = FUN_140e0d1c0(param_1,&uStack_40,0);
  uStack_30 = 0x141404ad8;
  free(auStack_28._0_8_);
  return uVar3;
}



/* FUNCTION 140e0d1c0 FUN_140e0d1c0 */

/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_140e0d1c0(longlong param_1,undefined8 param_2,undefined param_3)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  undefined auStackX_20 [8];
  undefined auStack_18 [8];
  undefined8 uStack_10;
  
  uStack_10 = 0xfffffffffffffffe;
  uVar2 = func_0x000140973de0();
  cVar1 = func_0x000140973e60(uVar2);
  if (cVar1 == '\0') {
    if ((*(longlong *)(param_1 + 0x148) == 0) || (*(int *)(param_1 + 0x150) == -1)) {
      return 0;
    }
    uVar2 = func_0x000140c8a230();
    cVar1 = func_0x000140c8a2d0(uVar2,param_2);
    if (cVar1 == '\0') {
      cVar1 = func_0x0001408b6220();
      if ((cVar1 != '\0') &&
         (cVar1 = func_0x000140cc4110(*(undefined8 *)(_DAT_141becd78 + 0x48),param_2,0),
         cVar1 == '\0')) {
        puVar3 = (undefined8 *)
                 func_0x000140cb1dd0(*(undefined8 *)(_DAT_141becd78 + 0x48),auStack_18,param_2,0);
        puVar3 = (undefined8 *)func_0x000140f78b60(auStackX_20,*puVar3);
        func_0x00014095f690(_DAT_141becd78,0xffffff00,0x1415d3358,*puVar3);
        func_0x000140f77530(auStackX_20);
        func_0x000140f74f30(auStack_18);
      }
      uVar2 = func_0x000140e0c090(*(undefined8 *)(param_1 + 0x148),*(undefined4 *)(param_1 + 0x150),
                                  param_2,param_3);
      return uVar2;
    }
    puVar3 = (undefined8 *)
             func_0x000140cb1dd0(*(undefined8 *)(_DAT_141becd78 + 0x48),auStack_18,param_2,0);
    puVar3 = (undefined8 *)func_0x000140f78b60(auStackX_20,*puVar3);
    func_0x00014095f690(_DAT_141becd78,0xffffff00,0x1415d3330,*puVar3);
    func_0x000140f77530(auStackX_20);
    func_0x000140f74f30(auStack_18);
  }
  return 1;
}


