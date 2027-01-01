import{E as Ot,F as cn,G as Mt,H as Li,I as Sa,J as Cr,K as Ia,L as Ca,M as Ea,U as Fi,c as Ci,da as Gi,e as kt,ea as Ua,f as Ei,fa as ki,g as Ui,ga as Oi,h as ga,ha as ut,hc as Pa,i as ba,j as Di,ja as Da,k as Ri,ka as Ra,la as Er,m as Ti,ma as Ta,n as Pi,q as _i,s as Ae,u as _e,v as Bi,x as xa}from"./chunk-HFH3YBQH.js";import{$ as To,$b as yi,$l as lt,Aa as Go,Ad as vr,Am as le,B as pi,Bm as ce,Bn as A,Ck as bi,Dl as Pe,Ej as vt,El as rn,Fd as Xe,Fg as $o,Fj as Lt,Fk as tn,Gi as gr,Gk as aa,H as Do,Hm as ue,I as Ro,Ij as ra,Im as ha,Jj as ia,Jm as da,Ka as Xt,Kd as Re,Kf as Qt,Kg as J,Km as Gt,Lf as Yo,Lg as Z,Lj as oa,Ll as N,M as We,Me as Vo,Nl as I,O as ze,Oc as yr,Og as ee,Ol as Qe,Pa as ko,Pj as Ft,Pk as nn,Pl as on,Qa as Oo,Qb as qo,Qg as Ce,Ql as D,Ra as Mo,Rg as $e,Rl as ua,Sb as di,Sk as sa,Sl as fa,Sm as Sr,T as z,Ta as mr,Tb as No,Tg as Ee,U as je,Ua as _t,Um as F,Un as Ir,V as b,Vg as Jt,Vm as ae,W as $,Wa as yt,Wg as Zt,Wl as C,Wm as U,Xa as pr,Xb as q,Xl as R,Xm as ya,Xn as Y,Yl as Oe,Za as hr,Zl as W,_b as Wo,_k as xi,_l as ma,aa as Cn,ah as Qo,am as Ii,ba as Po,bc as zo,bn as Aa,c as w,cm as Rn,cn as gt,d as Eo,ea as K,ec as jo,el as la,fc as Bt,fl as ca,fm as an,fn as Ue,g as cr,ga as _o,gc as L,gj as oe,gk as gi,gl as Ge,gn as va,hc as M,hh as Dn,hl as Si,hn as ct,ia as fe,ic as me,ih as Jo,j as ge,ja as Bo,jh as at,jn as ye,ka as He,kd as Ho,km as sn,kn as h,la as dt,lh as Zo,mg as Ko,ml as br,mm as ln,na as fr,nl as ke,nn as wa,oc as Ye,od as $t,om as de,on as g,pj as vi,pn as G,q as ur,qa as Lo,qb as dr,qj as en,rb as En,rg as Xo,rm as pa,s as Uo,sb as Ve,sc as Ie,sj as ea,sm as Je,sn as s,ta as te,tc as he,td as H,tn as v,u as Tt,ua as be,ud as Ke,v as Kt,vb as hi,vg as we,vj as ta,vk as V,vl as wt,wd as Ai,wg as wr,wj as na,xd as x,xl as st,ya as Fo,yc as At,yd as Ar,yg as ie,yj as wi,yl as Te,z as Pt,zb as pe,zf as Fe,zg as Un,zl as xr,zm as se}from"./chunk-PBCZACMN.js";var Hi=null,qt=new Map;async function Vi(){Hi=await import("./callbacks-N4A2G7HK.js")}var ol=new Map;function Nt(t,e,n){if(!(t instanceof Uint8Array)||e<0||n<0||e>t.byteLength-n)throw new RangeError("Invalid buffer range");return new Uint8Array(t.buffer,t.byteOffset+e,n)}function La(t){let e=globalThis.__awauiCanvases,n=e&&typeof e.get=="function"?e.get(t):null;return n||(typeof document<"u"&&typeof document.querySelector=="function"?document.querySelector(`canvas[data-awaui-handle="${t}"]`):null)}function Yi(t,e,n,r,i,o,a=null,l=null,c=!1){let f=qt.get(t);if(f)return f.lost?0:1;let u=La(t);if(!u||typeof u.getContext!="function")return 0;let m=null;try{m=u.getContext("webgl2",{alpha:!!r,premultipliedAlpha:!0,antialias:!!i,depth:!1,stencil:!1,preserveDrawingBuffer:!!o,failIfMajorPerformanceCaveat:c,powerPreference:"high-performance"})}catch{m=null}if(!m)return 0;let p=new AbortController,d={handle:t,canvas:u,gl:m,abort:p,lost:!1,fullLoc:null,solidLoc:null,variants:[],loc:null,vao:null,vaoConfigured:!1,perspectiveProgram:null,perspectiveVao:null,perspectiveLoc:null,pVaoConfigured:!1,triangleProgram:null,triangleVao:null,triangleLoc:null,tVaoConfigured:!1,activePipeline:0,blendMode:-1,unpackAligned:!1,lastUniformTarget:new Float32Array(4),hasUniformTarget:!1,lastUniformDst:new Float32Array(4),hasUniformDst:!1,boundTex:[-1,-1,-1,-1,-1],maskFallback:null,layerFallback:null,quadBits:0,activeTexSlot:-1,boundBuffer:null,boundOffset:-1,boundAttribPipeline:-1,textures:new Map,buffers:new Map,vboPool:[],vboUsed:0,instance:null,clipTexture:null,clipCapacity:0,passHeight:0,passTarget:0,targetWidth:0,targetHeight:0};return Ma(d,e,n,a,l)?(al(d),qt.set(t,d),1):0}function Ki(t){let e=qt.get(t);return!e||e.lost?0:e.gl.getParameter(e.gl.MAX_TEXTURE_SIZE)|0}function Fa(t){let e=qt.get(t);if(e){qt.delete(t);try{e.abort.abort()}catch{}for(let n of e.textures.values())qa(e,n);e.textures.clear(),$i(e,!0),e.clipTexture&&(e.gl.deleteTexture(e.clipTexture),e.clipTexture=null,e.clipCapacity=0),e.maskFallback&&e.gl.deleteTexture(e.maskFallback),e.layerFallback&&e.gl.deleteTexture(e.layerFallback),e.fullLoc&&e.gl.deleteProgram(e.fullLoc.program),e.solidLoc&&e.gl.deleteProgram(e.solidLoc.program);for(let n of e.variants)n&&e.gl.deleteProgram(n.program);e.vao&&(e.gl.deleteVertexArray(e.vao),e.vao=null),e.perspectiveProgram&&(e.gl.deleteProgram(e.perspectiveProgram),e.perspectiveProgram=null),e.perspectiveVao&&(e.gl.deleteVertexArray(e.perspectiveVao),e.perspectiveVao=null),e.triangleProgram&&(e.gl.deleteProgram(e.triangleProgram),e.triangleProgram=null),e.triangleVao&&(e.gl.deleteVertexArray(e.triangleVao),e.triangleVao=null)}}function Xi(t,e,n){let r=qt.get(t);return!r||r.lost||!e||!n?0:(r.sources&&(r.sources.tVertex=e,r.sources.tFragment=n),Ga(r,e,n)?1:0)}function Ga(t,e,n){let r=t.gl,i=Tn(r,e,n);return i?(t.triangleProgram=i,t.triangleVao=r.createVertexArray(),t.tVaoConfigured=!1,r.useProgram(i),t.triangleLoc={target:r.getUniformLocation(i,"u_target"),dst:r.getUniformLocation(i,"u_dst"),targetSize:r.getUniformLocation(i,"u_targetSize"),flipY:r.getUniformLocation(i,"u_flipY")},r.uniform1i(r.getUniformLocation(i,"u_lut"),1),r.uniform1i(r.getUniformLocation(i,"u_clip"),2),r.uniform1i(r.getUniformLocation(i,"u_dstTex"),3),r.uniform1i(r.getUniformLocation(i,"u_clips"),4),t.loc&&r.useProgram(t.loc.program),!0):!1}function al(t){let e=t.abort.signal;t.canvas.addEventListener("webglcontextlost",n=>{n.preventDefault(),ka(t)},{signal:e}),t.canvas.addEventListener("webglcontextrestored",()=>{sl(t)},{signal:e})}function ka(t){if(!t.lost){t.lost=!0,t.textures.clear(),$i(t,!1),t.clipTexture=null,t.clipCapacity=0,t.maskFallback=t.layerFallback=null,t.fullLoc=t.solidLoc=t.loc=null,t.variants.length=0,t.vao=null,t.vaoConfigured=!1,t.perspectiveProgram=null,t.perspectiveVao=null,t.pVaoConfigured=!1,t.perspectiveLoc=null,t.triangleProgram=null,t.triangleVao=null,t.tVaoConfigured=!1,t.triangleLoc=null,t.blendMode=-1,t.unpackAligned=!1,t.boundTex.fill(-1),t.activeTexSlot=-1;try{Hi?.OnContextLost(t.handle)}catch{}}}function sl(t){t.lost=!1;let e=t.canvas.getContext("webgl2");if(e){if(t.gl=e,t.textures.clear(),$i(t,!1),t.maskFallback=t.layerFallback=null,t.fullLoc=t.solidLoc=t.loc=null,t.variants.length=0,t.vao=null,t.vaoConfigured=!1,t.perspectiveProgram=null,t.perspectiveVao=null,t.pVaoConfigured=!1,t.triangleProgram=null,t.triangleVao=null,t.tVaoConfigured=!1,t.triangleLoc=null,t.blendMode=-1,t.unpackAligned=!1,t.boundTex.fill(-1),t.activeTexSlot=-1,t.sources&&!Ma(t,t.sources.vertex,t.sources.fragment,t.sources.pVertex,t.sources.pFragment)){t.lost=!0;return}t.sources?.tVertex&&t.sources?.tFragment&&Ga(t,t.sources.tVertex,t.sources.tFragment);try{Hi?.OnContextRestored(t.handle)}catch{}}}function _a(t,e,n){let r=t.createShader(e);return t.shaderSource(r,n),t.compileShader(r),t.getShaderParameter(r,t.COMPILE_STATUS)?r:(console.error("AwAUI WebGL shader compile failed: "+t.getShaderInfoLog(r)),t.deleteShader(r),null)}function Tn(t,e,n){let r=_a(t,t.VERTEX_SHADER,e),i=_a(t,t.FRAGMENT_SHADER,n);if(!r||!i)return r&&t.deleteShader(r),i&&t.deleteShader(i),null;let o=t.createProgram();return t.attachShader(o,r),t.attachShader(o,i),t.linkProgram(o),t.deleteShader(r),t.deleteShader(i),t.getProgramParameter(o,t.LINK_STATUS)?o:(console.error("AwAUI WebGL program link failed: "+t.getProgramInfoLog(o)),t.deleteProgram(o),null)}function Ni(t,e){t.useProgram(e);let n={program:e,coverage:t.getUniformLocation(e,"u_coverage"),layer:t.getUniformLocation(e,"u_layer"),clip:t.getUniformLocation(e,"u_clip"),samplers:-1,target:t.getUniformLocation(e,"u_target"),dst:t.getUniformLocation(e,"u_dst"),targetSize:t.getUniformLocation(e,"u_targetSize"),flipY:t.getUniformLocation(e,"u_flipY")};return t.uniform1i(n.coverage,0),t.uniform1i(t.getUniformLocation(e,"u_lut"),1),t.uniform1i(n.clip,2),t.uniform1i(t.getUniformLocation(e,"u_dstTex"),3),t.uniform1i(t.getUniformLocation(e,"u_clips"),4),n}function Mi(t,e){let n=t.gl;t.loc=e,n.useProgram(e.program),n.bindVertexArray(t.vao),e.targetSize&&n.uniform2f(e.targetSize,t.targetWidth,t.targetHeight),e.flipY&&n.uniform1f(e.flipY,t.passTarget===0?1:0),t.hasUniformTarget&&e.target&&n.uniform4f(e.target,t.lastUniformTarget[0],t.lastUniformTarget[1],t.lastUniformTarget[2],t.lastUniformTarget[3]),t.hasUniformDst&&e.dst&&n.uniform4f(e.dst,t.lastUniformDst[0],t.lastUniformDst[1],t.lastUniformDst[2],t.lastUniformDst[3])}var Wi=5,Oa=6,zi=1,ji=2,Ur=4;function Ba(t,e,n){let r=t.createTexture();return t.activeTexture(t.TEXTURE0+e),t.bindTexture(t.TEXTURE_2D,r),t.texStorage2D(t.TEXTURE_2D,1,n,3,3),t.texParameteri(t.TEXTURE_2D,t.TEXTURE_MIN_FILTER,t.NEAREST),t.texParameteri(t.TEXTURE_2D,t.TEXTURE_MAG_FILTER,t.NEAREST),t.texParameteri(t.TEXTURE_2D,t.TEXTURE_WRAP_S,t.CLAMP_TO_EDGE),t.texParameteri(t.TEXTURE_2D,t.TEXTURE_WRAP_T,t.CLAMP_TO_EDGE),r}function ll(t,e,n){let r=e.samplers<0?-1:e.samplers^n;r&zi&&t.uniform1i(e.coverage,n&zi?0:Wi),r&ji&&t.uniform1i(e.layer,n&ji?0:Oa),r&Ur&&t.uniform1i(e.clip,n&Ur?2:Wi),e.samplers=n}function cl(t,e,n,r){let i=n+r*176;if(!e||n<0||i>e.byteLength)return t.fullLoc;let o=1,a=0;for(let l=n+160;l<i;l+=176){let c=e.getUint32(l,!0);if(c===3&&(a|=zi),c===4&&(a|=ji),!(a&Ur)&&e.getFloat32(l-24,!0)!==0&&(a|=Ur),c>6)return c===7&&r===1&&e.getUint32(l+8,!0)<=8?qi(t,4):t.fullLoc;let f=e.getUint32(l+4,!0)&15,u=e.getUint32(l+12,!0);if(!(f===0&&u===0)){if(f>5||u>27)return t.fullLoc;if(u===2&&r===1&&c===4)return qi(t,5);u!==0?o=3:f!==5&&o!==3?o=6:o===1&&(o=2)}}return t.quadBits=a,o===1?t.solidLoc:qi(t,o)}function qi(t,e){if(t.variants[e]===void 0){let n=t.sources.fragment.replace("#define AWAUI_SIMPLE 0","#define AWAUI_SIMPLE "+e),r=Tn(t.gl,t.sources.vertex,n);t.variants[e]=r?Ni(t.gl,r):null}return t.variants[e]??t.fullLoc}function Ma(t,e,n,r,i){t.sources||(t.sources={vertex:e,fragment:n,pVertex:r,pFragment:i});let o=t.gl,a=Tn(o,e,n);if(!a)return!1;t.vao=o.createVertexArray(),o.bindVertexArray(t.vao),t.fullLoc=Ni(o,a),n.includes("#define AWAUI_PAINT")||(t.variants[3]=t.variants[4]=null),n.includes("#define AWAUI_BLEND")||(t.variants[5]=t.variants[6]=null);let l=n.replace("#define AWAUI_SIMPLE 0","#define AWAUI_SIMPLE 1");if(l!==n){let c=Tn(o,e,l);c&&(t.solidLoc=Ni(o,c))}if(t.loc=t.solidLoc??t.fullLoc,r&&i){let c=Tn(o,r,i);if(!c)return!1;t.perspectiveProgram=c,t.perspectiveVao=o.createVertexArray(),o.useProgram(c),t.perspectiveLoc={target:o.getUniformLocation(c,"u_target"),dst:o.getUniformLocation(c,"u_dst"),targetSize:o.getUniformLocation(c,"u_targetSize"),flipY:o.getUniformLocation(c,"u_flipY")},o.uniform1i(o.getUniformLocation(c,"u_coverage"),0),o.uniform1i(o.getUniformLocation(c,"u_clip"),2),o.uniform1i(o.getUniformLocation(c,"u_dstTex"),3),o.uniform1i(o.getUniformLocation(c,"u_clips"),4),o.useProgram(t.loc.program)}return t.solidLoc?.layer&&n.includes("sampler2D u_layer;")&&(t.maskFallback=Ba(o,Wi,o.R8),t.layerFallback=Ba(o,Oa,o.RGBA8),o.activeTexture(o.TEXTURE0),t.activeTexSlot=0),o.disable(o.DEPTH_TEST),o.disable(o.CULL_FACE),o.disable(o.SCISSOR_TEST),o.disable(o.BLEND),t.blendMode=0,!0}function qa(t,e){let n=t.gl;e.tex&&n.deleteTexture(e.tex),e.fbo&&n.deleteFramebuffer(e.fbo),e.readFbo&&n.deleteFramebuffer(e.readFbo),e.drawFbo&&n.deleteFramebuffer(e.drawFbo)}function ul(t,e,n,r,i,o,a){let l=t.gl,c=l.createTexture();l.activeTexture(l.TEXTURE0),t.activeTexSlot=0,t.boundTex[0]=-1,l.bindTexture(l.TEXTURE_2D,c),l.texParameteri(l.TEXTURE_2D,l.TEXTURE_MIN_FILTER,l.NEAREST),l.texParameteri(l.TEXTURE_2D,l.TEXTURE_MAG_FILTER,l.NEAREST),l.texParameteri(l.TEXTURE_2D,l.TEXTURE_WRAP_S,l.CLAMP_TO_EDGE),l.texParameteri(l.TEXTURE_2D,l.TEXTURE_WRAP_T,l.CLAMP_TO_EDGE);let f=i===2?l.R8:i===3&&l.RGBA16F?l.RGBA16F:l.RGBA8,u=(a||i===2)&&n>=32&&r>=32,m=u&&n<2048&&(n&n-1)===0?n+1:n,p=u&&r<2048&&(r&r-1)===0?r+1:r;l.texStorage2D(l.TEXTURE_2D,1,f,m,p);let d={tex:c,fbo:null,readFbo:null,drawFbo:null,w:n,h:r,format:i,usage:o,filter:0};if(a){let y=l.createFramebuffer();l.bindFramebuffer(l.FRAMEBUFFER,y),l.framebufferTexture2D(l.FRAMEBUFFER,l.COLOR_ATTACHMENT0,l.TEXTURE_2D,c,0),l.checkFramebufferStatus(l.FRAMEBUFFER)!==l.FRAMEBUFFER_COMPLETE&&console.error("AwAUI WebGL framebuffer incomplete for texture "+e),d.fbo=y,l.bindFramebuffer(l.FRAMEBUFFER,null)}t.textures.set(e,d)}function Na(t,e){if(e.fbo)return e.fbo;if(e.readFbo)return e.readFbo;let n=t.gl,r=n.createFramebuffer();return n.bindFramebuffer(n.READ_FRAMEBUFFER,r),n.framebufferTexture2D(n.READ_FRAMEBUFFER,n.COLOR_ATTACHMENT0,n.TEXTURE_2D,e.tex,0),e.readFbo=r,r}function fl(t,e){if(e.fbo)return e.fbo;if(e.drawFbo)return e.drawFbo;let n=t.gl,r=n.createFramebuffer();return n.bindFramebuffer(n.DRAW_FRAMEBUFFER,r),n.framebufferTexture2D(n.DRAW_FRAMEBUFFER,n.COLOR_ATTACHMENT0,n.TEXTURE_2D,e.tex,0),e.drawFbo=r,r}function ml(t,e,n,r,i,o,a,l,c,f){let u=t.textures.get(e);if(!u)return;let m=t.gl;t.activeTexSlot!==0&&(m.activeTexture(m.TEXTURE0),t.activeTexSlot=0),t.boundTex[0]!==e&&(m.bindTexture(m.TEXTURE_2D,u.tex),t.boundTex[0]=e),t.unpackAligned||(m.pixelStorei(m.UNPACK_ALIGNMENT,1),t.unpackAligned=!0),m.texSubImage2D(m.TEXTURE_2D,0,n,r,i,o,u.format===2?m.RED:m.RGBA,m.UNSIGNED_BYTE,Nt(a,l+c,f))}function pl(t,e,n,r,i,o,a,l,c){let f=t.gl,u=e===0?null:t.textures.get(e),m=t.textures.get(a);if(!m)return;let p=u?u.h:t.canvas.height;f.disable(f.SCISSOR_TEST),f.bindFramebuffer(f.READ_FRAMEBUFFER,u?Na(t,u):null),f.bindFramebuffer(f.DRAW_FRAMEBUFFER,fl(t,m));let d=e===0?p-r:r,y=e===0?p-(r+o):r+o;f.blitFramebuffer(n,d,n+i,y,l,c,l+i,c+o,f.COLOR_BUFFER_BIT,f.NEAREST)}function hl(t,e,n,r){let i=t.gl;if(t.activeTexSlot!==4&&(i.activeTexture(i.TEXTURE4),t.activeTexSlot=4),t.boundTex[4]=-1,t.clipTexture?i.bindTexture(i.TEXTURE_2D,t.clipTexture):(t.clipTexture=i.createTexture(),t.clipCapacity=0,i.bindTexture(i.TEXTURE_2D,t.clipTexture),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_MIN_FILTER,i.NEAREST),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_MAG_FILTER,i.NEAREST),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_WRAP_S,i.CLAMP_TO_EDGE),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_WRAP_T,i.CLAMP_TO_EDGE)),r<=0||r%64!==0){t.clipCapacity===0&&(i.texImage2D(i.TEXTURE_2D,0,i.RGBA32F,4,1,0,i.RGBA,i.FLOAT,null),t.clipCapacity=1);return}let o=r/64,a=Nt(e,n,r),l=new Float32Array(a.buffer,a.byteOffset,r>>2);o<=t.clipCapacity&&typeof i.texSubImage2D=="function"?i.texSubImage2D(i.TEXTURE_2D,0,0,0,4,o,i.RGBA,i.FLOAT,l):(i.texImage2D(i.TEXTURE_2D,0,i.RGBA32F,4,o,0,i.RGBA,i.FLOAT,l),t.clipCapacity=o)}function dl(t,e,n,r,i,o,a,l){let c=t.gl,f=La(n);t.activeTexSlot!==0&&(c.activeTexture(c.TEXTURE0),t.activeTexSlot=0),t.boundTex[0]=e;let u=t.textures.get(e);if(u)c.bindTexture(c.TEXTURE_2D,u.tex),u.w=r,u.h=i;else{let d=c.createTexture();c.bindTexture(c.TEXTURE_2D,d),c.texParameteri(c.TEXTURE_2D,c.TEXTURE_MIN_FILTER,c.NEAREST),c.texParameteri(c.TEXTURE_2D,c.TEXTURE_MAG_FILTER,c.NEAREST),c.texParameteri(c.TEXTURE_2D,c.TEXTURE_WRAP_S,c.CLAMP_TO_EDGE),c.texParameteri(c.TEXTURE_2D,c.TEXTURE_WRAP_T,c.CLAMP_TO_EDGE),u={tex:d,fbo:null,readFbo:null,drawFbo:null,w:r,h:i,format:o,usage:1,filter:0},t.textures.set(e,u)}if(!f)return;c.UNPACK_FLIP_Y_WEBGL!==void 0&&c.pixelStorei(c.UNPACK_FLIP_Y_WEBGL,a?1:0),c.UNPACK_PREMULTIPLY_ALPHA_WEBGL!==void 0&&c.pixelStorei(c.UNPACK_PREMULTIPLY_ALPHA_WEBGL,l?1:0);let m=o===3&&c.RGBA16F?c.RGBA16F:c.RGBA8,p=o===3&&c.HALF_FLOAT?c.HALF_FLOAT:c.UNSIGNED_BYTE;c.texImage2D(c.TEXTURE_2D,0,m,c.RGBA,p,f),c.UNPACK_FLIP_Y_WEBGL!==void 0&&c.pixelStorei(c.UNPACK_FLIP_Y_WEBGL,0),c.UNPACK_PREMULTIPLY_ALPHA_WEBGL!==void 0&&c.pixelStorei(c.UNPACK_PREMULTIPLY_ALPHA_WEBGL,0)}function yl(t,e,n){if(t.boundBuffer===e&&t.boundOffset===n&&t.boundAttribPipeline===t.activePipeline)return;let r=t.gl;if(r.bindBuffer(r.ARRAY_BUFFER,e),t.activePipeline===4){if(!t.pVaoConfigured){for(let i=0;i<8;i++)r.enableVertexAttribArray(i),r.vertexAttribDivisor(i,1);t.pVaoConfigured=!0}for(let i=0;i<8;i++)r.vertexAttribPointer(i,4,r.FLOAT,!1,128,n+i*16)}else if(t.activePipeline===10){if(!t.tVaoConfigured){for(let i=0;i<9;i++)r.enableVertexAttribArray(i),r.vertexAttribDivisor(i,1);t.tVaoConfigured=!0}for(let i=0;i<9;i++)r.vertexAttribPointer(i,4,r.FLOAT,!1,144,n+i*16)}else{if(!t.vaoConfigured){for(let i=0;i<11;i++)r.enableVertexAttribArray(i),r.vertexAttribDivisor(i,1);t.vaoConfigured=!0}for(let i=0;i<10;i++)r.vertexAttribPointer(i,4,r.FLOAT,!1,176,n+i*16);r.vertexAttribIPointer(10,4,r.UNSIGNED_INT,176,n+160)}t.boundBuffer=e,t.boundOffset=n,t.boundAttribPipeline=t.activePipeline}function Al(t,e){let n=t.gl,r;t.vboUsed<t.vboPool.length?r=t.vboPool[t.vboUsed++]:(r={buf:n.createBuffer(),cap:0},t.vboPool.push(r),t.vboUsed++),n.bindBuffer(n.ARRAY_BUFFER,r.buf);let i=e.byteLength;return i<=r.cap&&typeof n.bufferSubData=="function"?n.bufferSubData(n.ARRAY_BUFFER,0,e):(n.bufferData(n.ARRAY_BUFFER,e,n.DYNAMIC_DRAW??n.STATIC_DRAW),r.cap=i),r.buf}function Wa(t){t.buffers&&t.buffers.clear(),t.vboUsed=0,t.instance=null,t.boundBuffer=null,t.boundOffset=-1,t.boundAttribPipeline=-1}function $i(t,e){if(e&&t.vboPool)for(let n=0;n<t.vboPool.length;n++)t.gl.deleteBuffer(t.vboPool[n].buf);t.vboPool&&(t.vboPool.length=0),Wa(t)}function za(t,e,n,r,i){let o=qt.get(t);if(!o)return 2;if(o.lost||o.gl.isContextLost())return 1;try{let a=Nt(r,0,i),l=Nt(e,0,n),c=new DataView(l.buffer,l.byteOffset,l.byteLength);return vl(o,c,a,0),o.gl.isContextLost()?(ka(o),1):0}catch(a){return console.error("AwAUI WebGL interpreter failed: "+(a&&a.stack?a.stack:a)),2}finally{Wa(o)}}function vl(t,e,n,r){let i=t.gl,o=0,a=()=>{let f=e.getInt32(o,!0);return o+=4,f},l=()=>{let f=e.getFloat32(o,!0);return o+=4,f},c=()=>e.getUint8(o++);for(;o<e.byteLength;){let f=e.getUint8(o++);switch(f){case 1:{let u=a(),m=a(),p=a(),d=c(),y=c(),S=c();ul(t,u,m,p,d,y,S!==0);break}case 2:{let u=a(),m=t.textures.get(u);if(m){qa(t,m),t.textures.delete(u);for(let p=0;p<t.boundTex.length;p++)t.boundTex[p]===u&&(t.boundTex[p]=-1)}break}case 3:{let u=a(),m=a(),p=a(),d=a(),y=a(),S=a(),E=a();ml(t,u,m,p,d,y,n,r,S,E);break}case 4:{let u=a(),m=a(),p=a(),d=a(),y=a(),S=a(),E=a(),j=a();pl(t,u,m,p,d,y,S,E,j);break}case 5:{let u=a(),m=a(),p=a(),d=c(),y=l(),S=l(),E=l(),j=l();if(t.passTarget=u,u===0)t.canvas.width!==m&&(t.canvas.width=m),t.canvas.height!==p&&(t.canvas.height=p),i.bindFramebuffer(i.FRAMEBUFFER,null),t.passHeight=t.canvas.height;else{let P=t.textures.get(u);if(!P||!P.fbo)throw new Error("Render target texture "+u+" is missing.");i.bindFramebuffer(i.FRAMEBUFFER,P.fbo),t.passHeight=P.h}t.targetWidth=m,t.targetHeight=p,t.activePipeline=0,t.hasUniformTarget=!1,t.hasUniformDst=!1,t.boundBuffer=null,t.boundOffset=-1,i.viewport(0,0,m,p),i.disable(i.SCISSOR_TEST),Mi(t,t.loc),i.colorMask(!0,!0,!0,!0),d===1?(i.clearColor(y,S,E,j),i.clear(i.COLOR_BUFFER_BIT)):d===2&&u!==0&&i.invalidateFramebuffer(i.DRAW_FRAMEBUFFER,[i.COLOR_ATTACHMENT0]);break}case 6:i.disable(i.SCISSOR_TEST);break;case 7:{let u=c(),m=c();if(u===0)t.activePipeline!==0&&(t.activePipeline=0,t.boundBuffer=null,Mi(t,t.loc));else if(u===4){if(!t.perspectiveProgram)throw new Error("PerspectiveQuad pipeline is not initialized.");t.activePipeline!==4&&(t.activePipeline=4,t.boundBuffer=null,i.useProgram(t.perspectiveProgram),i.bindVertexArray(t.perspectiveVao),t.perspectiveLoc.targetSize&&i.uniform2f(t.perspectiveLoc.targetSize,t.targetWidth,t.targetHeight),t.perspectiveLoc.flipY&&i.uniform1f(t.perspectiveLoc.flipY,t.passTarget===0?1:0),t.hasUniformTarget&&t.perspectiveLoc.target&&i.uniform4f(t.perspectiveLoc.target,t.lastUniformTarget[0],t.lastUniformTarget[1],t.lastUniformTarget[2],t.lastUniformTarget[3]),t.hasUniformDst&&t.perspectiveLoc.dst&&i.uniform4f(t.perspectiveLoc.dst,t.lastUniformDst[0],t.lastUniformDst[1],t.lastUniformDst[2],t.lastUniformDst[3]))}else if(u===10){if(!t.triangleProgram)throw new Error("TriangleMesh pipeline is not initialized.");t.activePipeline!==10&&(t.activePipeline=10,t.boundBuffer=null,i.useProgram(t.triangleProgram),i.bindVertexArray(t.triangleVao),t.triangleLoc.targetSize&&i.uniform2f(t.triangleLoc.targetSize,t.targetWidth,t.targetHeight),t.triangleLoc.flipY&&i.uniform1f(t.triangleLoc.flipY,t.passTarget===0?1:0),t.hasUniformTarget&&t.triangleLoc.target&&i.uniform4f(t.triangleLoc.target,t.lastUniformTarget[0],t.lastUniformTarget[1],t.lastUniformTarget[2],t.lastUniformTarget[3]),t.hasUniformDst&&t.triangleLoc.dst&&i.uniform4f(t.triangleLoc.dst,t.lastUniformDst[0],t.lastUniformDst[1],t.lastUniformDst[2],t.lastUniformDst[3]))}else throw new Error("Unknown pipeline kind "+u+".");let p=m===0?0:1;if(t.blendMode!==p)if(t.blendMode=p,p===0)i.disable(i.BLEND);else if(u===10){if(!t.triangleProgram)throw new Error("TriangleMesh pipeline is not initialized.");t.activePipeline!==10&&(t.activePipeline=10,t.boundBuffer=null,i.useProgram(t.triangleProgram),i.bindVertexArray(t.triangleVao),t.triangleLoc.targetSize&&i.uniform2f(t.triangleLoc.targetSize,t.targetWidth,t.targetHeight),t.triangleLoc.flipY&&i.uniform1f(t.triangleLoc.flipY,t.passTarget===0?1:0),t.hasUniformTarget&&t.triangleLoc.target&&i.uniform4f(t.triangleLoc.target,t.lastUniformTarget[0],t.lastUniformTarget[1],t.lastUniformTarget[2],t.lastUniformTarget[3]),t.hasUniformDst&&t.triangleLoc.dst&&i.uniform4f(t.triangleLoc.dst,t.lastUniformDst[0],t.lastUniformDst[1],t.lastUniformDst[2],t.lastUniformDst[3]))}else i.enable(i.BLEND),i.blendEquation(i.FUNC_ADD),i.blendFuncSeparate(i.ONE,i.ONE_MINUS_SRC_ALPHA,i.ONE,i.ONE_MINUS_SRC_ALPHA);break}case 8:{let u=a(),m=a(),p=a(),d=a();i.enable(i.SCISSOR_TEST);let y=t.passTarget===0?t.passHeight-(m+d):m;i.scissor(u,y,p,d);break}case 9:{let u=c(),m=a(),p=c(),d=t.textures.get(m);if(!d)break;let y=t.boundTex[u]!==m,S=d.filter!==p;if((y||S)&&(t.activeTexSlot!==u&&(i.activeTexture(i.TEXTURE0+u),t.activeTexSlot=u),y&&(i.bindTexture(i.TEXTURE_2D,d.tex),t.boundTex[u]=m),S)){let E=p===1?i.LINEAR:i.NEAREST;i.texParameteri(i.TEXTURE_2D,i.TEXTURE_MIN_FILTER,E),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_MAG_FILTER,E),d.filter=p}break}case 10:{let u=c(),m=a(),p=a(),d=a(),y=a(),S=a();if(u===0){let E=t.buffers.get(m);if(!E){let j=Nt(n,r+y,S);E={buffer:Al(t,j),data:t.solidLoc?new DataView(j.buffer,j.byteOffset,j.byteLength):null,rangeOffset:p,rangeLength:d},t.buffers.set(m,E)}E.rangeOffset=p,E.rangeLength=d,t.instance=E}else if(u===2){let E=t.instance&&t.buffers.get(m)===t.instance&&t.instance.rangeOffset===p&&t.instance.rangeLength===d;hl(t,n,r+y+p,E?0:d)}break}case 11:{let u=c(),m=a(),p=a(),d=t.activePipeline===4?t.perspectiveLoc:t.activePipeline===10?t.triangleLoc:t.loc;if(u!==1||!d)break;let y=Nt(n,r+m,p),S=new DataView(y.buffer,y.byteOffset,y.byteLength);if(p>=16){let E=S.getFloat32(0,!0),j=S.getFloat32(4,!0),P=S.getFloat32(8,!0),T=S.getFloat32(12,!0);t.lastUniformTarget[0]=E,t.lastUniformTarget[1]=j,t.lastUniformTarget[2]=P,t.lastUniformTarget[3]=T,t.hasUniformTarget=!0,d.target&&i.uniform4f(d.target,E,j,P,T)}if(p>=32){let E=S.getFloat32(16,!0),j=S.getFloat32(20,!0),P=S.getFloat32(24,!0),T=S.getFloat32(28,!0);t.lastUniformDst[0]=E,t.lastUniformDst[1]=j,t.lastUniformDst[2]=P,t.lastUniformDst[3]=T,t.hasUniformDst=!0,d.dst&&i.uniform4f(d.dst,E,j,P,T)}break}case 12:{let u=a(),m=a(),p=a();if(!t.instance||u<=0||m<=0)break;let d=t.activePipeline===4?128:t.activePipeline===10?144:176,y=t.instance.rangeOffset+p*d;if(t.solidLoc&&t.activePipeline===0){let S=cl(t,t.instance.data,y,m);S!==t.loc&&Mi(t,S),S.layer&&t.maskFallback&&S.samplers!==t.quadBits&&ll(i,S,t.quadBits)}yl(t,t.instance.buffer,y),i.drawArraysInstanced(i.TRIANGLE_STRIP,0,u,m);break}case 13:{let u=a(),m=a(),p=a(),d=a(),y=a(),S=a();wl(t,ol.get(S),u,m,p,d,y,0);break}case 14:i.flush();break;case 15:{let u=a(),m=a(),p=a(),d=a(),y=c(),S=c(),E=c();dl(t,u,m,p,d,y,S!==0,E!==0);break}default:throw new Error("Unknown WebGL command opcode "+f+".")}}}function wl(t,e,n,r,i,o,a,l){let c=t.gl,f=n===0?null:t.textures.get(n);if(!f&&n!==0)return;let u=f?f.h:t.canvas.height;c.bindFramebuffer(c.FRAMEBUFFER,f?Na(t,f):null);let m=new Uint8Array(o*a*4);c.readPixels(r,f?i:u-(i+a),o,a,c.RGBA,c.UNSIGNED_BYTE,m);let p=f?f.format:0,d=p===2?1:4,y=Nt(e,l,o*a*d),S=n===0;for(let E=0;E<a;E++){let j=(S?a-1-E:E)*o*4;if(d===1){let P=E*o;for(let T=0;T<o;T++)y[P+T]=m[j+T*4]}else if(p===1){let P=E*o*4;for(let T=0;T<o*4;T+=4)y[P+T]=m[j+T+2],y[P+T+1]=m[j+T+1],y[P+T+2]=m[j+T],y[P+T+3]=m[j+T+3]}else y.set(m.subarray(j,j+o*4),E*o*4)}}var gl={type:"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuHandleKind",width:8,unsigned:!0,flags:!1,names:["None","DxgiNtHandle","DxgiGlobalHandle","IOSurface","DmaBufFd","VulkanOpaqueFd","HardwareBuffer","WebCanvasHandle"],values:[0n,1n,2n,3n,4n,5n,6n,7n],format:ge},bl={type:"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuSyncKind",width:8,unsigned:!0,flags:!1,names:["None","DxgiKeyedMutex","MetalSharedEvent","ExternalSemaphore","ImplicitSameQueue"],values:[0n,1n,2n,3n,4n],format:ge},Wt=class t{constructor(e,n,r,i,o,a,l,c){w(this,["[AwAUI.Render]AwAUI.Render.Rhi.GpuCapabilities","System.Object"],t.prototype,null,"AwAUI.Render.Rhi.GpuCapabilities"),this.TXt=e|0,this.Gds=!!n,this.xXt=!!r,this.vXt=!!i,this.DXt=!!o,this.BXt=!!a,this.RXt=!!l,this.VXt=!!c}TXt=0;RXt=!1;Eds=!1;Tds=!1;xds=!1;xXt=!1;vXt=!1;Gds=!1;VXt=!1;BXt=!1;vds=!1;Dds=!1;DXt=!1;NXt=!1;KY(){return s(this).TXt}FXt(){return s(this).xXt}Bds(){return s(this).vXt}Rds(){return s(this).DXt}MXt(){return s(this).Dds}Vds(){return s(this).BXt}Nds(){return s(this).RXt}Fds(){return s(this).VXt}Mds(){return s(this).Tds}Pds(){return s(this).vds}Lds(){return s(this).Eds}PXt(){return s(this).xds}_ds(){return s(this).NXt}tut(e){this.NXt=!!e}},Pn=class{DeviceLost=null;kds(){return 2048}IsTextureInUse(e){return 0}TrimMemory(e){}add_DeviceLost(e){let n,r=this.DeviceLost;do{n=r;let i=ye(Tt(n,e),"System.Action");r=Fe(z(this,"DeviceLost",ja),i,n)}while(r!==n)}remove_DeviceLost(e){let n,r=this.DeviceLost;do{n=r;let i=ye(Pt(n,e),"System.Action");r=Fe(z(this,"DeviceLost",ja),i,n)}while(r!==n)}OnDeviceLost(){(0,s(this).DeviceLost)?.()}le(){}},_n=class t{constructor(e,n,r,i,o){w(this,["[AwAUI.Render]AwAUI.Render.Rhi.GpuDeviceInteropInfo","System.Object"],t.prototype,null,"AwAUI.Render.Rhi.GpuDeviceInteropInfo",["$backing$AdapterLuid","$backing$DeviceUuid"]),this.Wds=e??ae("[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuHandleKind[]",xl),this.jds=n??ae("[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuSyncKind[]",Sl);let a=h(r);this.$backing$AdapterLuid=h(a,this.$backing$AdapterLuid);let l=h(i);this.$backing$DeviceUuid=h(l,this.$backing$DeviceUuid),this.Zds=o}$backing$AdapterLuid=new Qt;$backing$DeviceUuid=new Qt;Zds=0;Wds=null;jds=null};function ja(t,e){return G(t,e,()=>t[e],n=>{t[e]=n})}b(new URL("./AwAUI/Render/Rhi/GpuDevice.js",import.meta.url).href,[["[AwAUI.Render]AwAUI.Render.Rhi.GpuCapabilities",Wt.prototype,null,[],!1],["[AwAUI.Render]AwAUI.Render.Rhi.GpuDeviceInteropInfo",_n.prototype,null,[],!1]],[],[],[],null);function xl(t){return Ue(F($(Uint8Array),t,"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuHandleKind",null),null,gl)}function Sl(t){return Ue(F($(Uint8Array),t,"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuSyncKind",null),null,bl)}var Bn=class{UploadTextureImmediate(e,n,r,i){let o=h(n);this.UploadTexture(e,o,r,i)}AcquireExternalSync(e,n){return 1}ReleaseExternalSync(e,n){}le(){}},Ln=class{le(){}},Dr=class t{constructor(){w(this,["[AwAUI.Render]AwAUI.Render.Rhi.GpuRenderPassDesc","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Render.Rhi.GpuRenderPassDesc")}tx=new Xe;o0e=0;q0=null;static ue(e,n){return n??=new t,n.tx=h(e.tx,n.tx),n.o0e=e.o0e,n.q0=e.q0,n}$fieldsEqual(e){return!(!v(this.q0,e.q0,"[AwAUI.Render]AwAUI.Render.Rhi.GpuTexture")||!v(this.o0e,e.o0e,"[AwAUI.Render]AwAUI.Render.Rhi.GpuLoadAction")||!v(this.tx,e.tx,"[AwAUI.Foundation]AwAUI.Color"))}$hashCode(){return(this.q0??null)!==null?K(this.q0,"[AwAUI.Render]AwAUI.Render.Rhi.GpuTexture"):K(this.o0e,"[AwAUI.Render]AwAUI.Render.Rhi.GpuLoadAction")}static ce(e,n,r){let i=new t;return i.le(e,n,r),i}le(e,n,r){this.q0=e??(()=>{throw I(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"target")})(),this.o0e=n,this.tx=h(r,this.tx)}Ka(){return this.q0}Yds(){return this.o0e}G3(){return h(this.tx)}},Fn=class{le(){}};b(new URL("./AwAUI/Render/Rhi/GpuCommandList.js",import.meta.url).href,[["[AwAUI.Render]AwAUI.Render.Rhi.GpuRenderPassDesc",Dr.prototype,Dr.ue,[],!1]],[],[],["../../Color.js"],null);var bt=class t{LXt=!1;Tg(){return s(this).LXt}Ods(e){s(this).LXt=!!e}Dispose(){t.prototype.Tg.call(this)||(t.prototype.Ods.call(this,1),s(this).Release())}le(){}},Gn=class extends bt{bi=0;le(e){bt.prototype.le.call(this),s(this).bi=e|0}Sn(){return this.bi}},un=class t{constructor(){w(this,["[AwAUI.Render]AwAUI.Render.Rhi.GpuBufferRange","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Render.Rhi.GpuBufferRange")}ine=null;bi=0;$backing$Offset=0;static ue(e,n){return n??=new t,n.ine=e.ine,n.bi=e.bi,n.$backing$Offset=e.$backing$Offset,n}$fieldsEqual(e){return!(!v(this.ine,e.ine,"[AwAUI.Render]AwAUI.Render.Rhi.GpuBuffer")||!v(this.$backing$Offset,e.$backing$Offset,"System.Int32")||!v(this.bi,e.bi,"System.Int32"))}$hashCode(){return(this.ine??null)!==null?K(this.ine,"[AwAUI.Render]AwAUI.Render.Rhi.GpuBuffer"):K(this.$backing$Offset,"System.Int32")}static ce(e,n,r){let i=new t;return i.le(e,n,r),i}le(e,n,r){this.ine=e,this.$backing$Offset=n|0,this.bi=r|0}qY(){return this.ine}Us(){return this.$backing$Offset}Sn(){return this.bi}},kn=class extends bt{PrepareForFrame(e){}_Xt(){return 0}le(){bt.prototype.le.call(this)}},ft=class extends bt{Dp=0;$backing$Height=0;xJ=0;$backing$Width=0;le(e,n,r,i){bt.prototype.le.call(this),s(this).$backing$Width=e|0,this.$backing$Height=n|0,this.Dp=r,this.xJ=i}ge(){return s(this).$backing$Width}fe(){return s(this).$backing$Height}Ht(){return _e.ce(this.ge(),this.fe())}xi(){return this.Dp}sBe(){return this.xJ}static BytesPerPixel(e){switch(e|0){case 2:return 1;case 3:return 8;default:return 4}}},Rr=class t{constructor(){w(this,["[AwAUI.Render]AwAUI.Render.Rhi.GpuTextureDesc","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Render.Rhi.GpuTextureDesc")}Dp=0;$backing$Height=0;la=null;xJ=0;$backing$Width=0;static ue(e,n){return n??=new t,n.Dp=e.Dp,n.$backing$Height=e.$backing$Height,n.la=e.la,n.xJ=e.xJ,n.$backing$Width=e.$backing$Width,n}$fieldsEqual(e){return!(!v(this.$backing$Width,e.$backing$Width,"System.Int32")||!v(this.$backing$Height,e.$backing$Height,"System.Int32")||!v(this.Dp,e.Dp,"[AwAUI.Render]AwAUI.Render.Rhi.GpuTextureFormat")||!v(this.xJ,e.xJ,"[AwAUI.Render]AwAUI.Render.Rhi.GpuTextureUsage")||!v(this.la,e.la,"System.String"))}$hashCode(){return K(this.$backing$Width,"System.Int32")}static ce(e,n,r,i,o){let a=new t;return a.le(e,n,r,i,o),a}le(e,n,r,i,o){if((e|0)<=0)throw I(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"width");if((n|0)<=0)throw I(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"height");this.$backing$Width=e|0,this.$backing$Height=n|0,this.Dp=r,this.xJ=i,this.la=o}ge(){return this.$backing$Width}fe(){return this.$backing$Height}xi(){return this.Dp}sBe(){return this.xJ}};b(new URL("./AwAUI/Render/Rhi/GpuResources.js",import.meta.url).href,[["[AwAUI.Render]AwAUI.Render.Rhi.GpuBufferRange",un.prototype,un.ue,[],!1],["[AwAUI.Render]AwAUI.Render.Rhi.GpuTextureDesc",Rr.prototype,Rr.ue,[],!1]],[],[],["../../Pixels.js"],null);var On=class t extends Gn{constructor(e,n,r){super(),w(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLBuffer","[AwAUI.Render]AwAUI.Render.Rhi.GpuBuffer","[AwAUI.Render]AwAUI.Render.Rhi.GpuResource","System.IDisposable","System.Object"],t.prototype,null,"AwAUI.Rhi.WebGL.WebGLBuffer"),Gn.prototype.le.call(this,n),this.$backing$Id=e|0,this.kXt=r|0}kXt=0;$backing$Id=0;He(){return this.$backing$Id}Hds(){return this.kXt}Release(){}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},Ze=class t extends Fn{constructor(e){super(),w(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLSubmission","[AwAUI.Render]AwAUI.Render.Rhi.GpuSubmission","System.Object"],t.prototype,null,"AwAUI.Rhi.WebGL.WebGLSubmission"),Fn.prototype.le.call(this),this.WY=e}WY=null},zt=class t extends ft{constructor(e,n,r,i,o,a,l,c,f,u){super(),w(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture","[AwAUI.Render]AwAUI.Render.Rhi.GpuTexture","[AwAUI.Render]AwAUI.Render.Rhi.GpuResource","System.IDisposable","System.Object"],t.prototype,null,"AwAUI.Rhi.WebGL.WebGLTexture"),ft.prototype.le.call(this,r,i,o,a),this.Zo=e,this.$backing$Id=n|0,this.WXt=!!l,this.jXt=c|0,this.ZXt=!!f,this.YXt=!!u}jXt=0;ZXt=!1;YXt=!1;OXt=!1;$backing$Id=0;WXt=!1;Zo=null;He(){return this.$backing$Id}HXt(){return this.OXt}lBe(e){this.OXt=!!e}Qds(){return this.WXt}QXt(){return this.jXt}dte(){return(this.QXt()|0)>0?1:0}zds(){return this.ZXt}Xds(){return this.YXt}Release(){this.Qds()&&s(this.Zo).ReleaseTexture(this)}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}};b(new URL("./AwAUI/Rhi/WebGL/WebGLResources.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLBuffer",On.prototype,null,[],!1],["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLSubmission",Ze.prototype,null,[],!1],["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture",zt.prototype,null,[],!1]],[],[],["../../Render/Rhi/GpuCommandList.js","../../Render/Rhi/GpuResources.js"],null);var Il={type:"[AwAUI.Render]AwAUI.Render.Rhi.GpuPipelineKind",width:8,unsigned:!0,flags:!1,names:["Quad","QuadFast","QuadFilter","QuadFramebufferFetch","PerspectiveQuad","QuadGlass","CircleRun","QuadLcd","CapsuleRun","QuadSolid","TriangleMesh"],values:[0n,1n,2n,3n,4n,5n,6n,7n,8n,9n,10n],format:ge},Mn=class t extends Bn{constructor(e,n){super(),w(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLCommandList","[AwAUI.Render]AwAUI.Render.Rhi.GpuCommandList","System.IDisposable","System.Object"],t.prototype,null,"AwAUI.Rhi.WebGL.WebGLCommandList"),this.zXt=he("System.Collections.Generic.List<[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLReadback>",null),Bn.prototype.le.call(this),this.Zo=e,this.tI=n}Zo=null;WV=!1;tI=null;cN=null;XXt=!1;zXt=null;nut=null;L5=!1;Upload(e,n){if(this.ThrowIfDone(),(n|0)<16||n&n-1)throw I(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"alignment");let r=s(this.tI).AppendData(e,4);return un.ce(new On(s(this.Zo).AllocateBufferId(),be(e),r),0,be(e))}UploadTexture(e,n,r,i){this.ThrowIfDone(),this.ThrowIfInPass();let o=ye(e,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture");if(!n.qe()){if((n.we()|0)<0||(n.Ue()|0)<0||(n.Le()|0)>(s(o).ge()|0)||(n.ke()|0)>(o.fe()|0))throw I(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"region");let a=ft.BytesPerPixel(s(o).xi()),l=Math.imul(n.ge(),a);if((i|0)<l)throw I(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"rowBytes");let c=BigInt.asIntN(64,BigInt(i)*BigInt(n.fe()-1|0)+BigInt(l));if(BigInt(be(r))<c)throw I(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Not enough pixel data for the region.",null,"data");let f=this.tI,u=s(o).He(),m=h(n),p=o.xi();s(f).UploadTexture(u,m,r,i,p)}}CopyTexture(e,n,r,i,o){this.ThrowIfDone(),this.ThrowIfInPass();let a=ye(e,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture"),l=ye(r,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture");if((s(a).xi()|0)!==(s(l).xi()|0))throw I(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Texture formats must match.",null,"destination");if(!n.qe()){if((n.we()|0)<0||(n.Ue()|0)<0||(n.Le()|0)>(s(a).ge()|0)||(n.ke()|0)>(a.fe()|0)||(i|0)<0||(o|0)<0||(i+n.ge()|0)>(s(l).ge()|0)||(o+n.fe()|0)>(l.fe()|0))throw I(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"sourceRect");let c=this.tI,f=s(a).He(),u=h(n),m=s(l).He();s(c).CopyTexture(f,u,m,i,o)}}BeginRenderPass(e){this.ThrowIfDone(),this.ThrowIfInPass();let n=ye(e.get().Ka(),"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture");if(!(s(n).sBe()&2))throw I(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"The texture is not a render target.",null,"desc");let r=this.tI,i=s(n).He(),o=n.ge(),a=n.fe(),l=e.get().Yds(),c=e.get().G3();s(r).BeginPass(i,o,a,l,c);let f=new Tr(this,this.tI,n);return this.cN=f,this.cN}PassEnded(e){this.cN===e&&(this.cN=null)}Present(e){this.ThrowIfDone();let n=A(e,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLSwapchain")!==null?1:0;this.XXt=!!n}Submit(){if(this.ThrowIfDone(),(this.cN??null)!==null)throw I(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"End the render pass before submitting.",null,null);this.WV=!0,this.XXt&&s(this.tI).Present(),this.L5=!0;let e=this.tI;this.tI=null;{let r=null;try{let i=this.Zo,o=s(e).sut(),a=e.lut(),l=e.Jds(),c=e.Kds(),f=s(i).Submit(o,a,l,c);this.nut=f}catch(i){throw r=N(i),i}finally{s(this.Zo).ReturnEncoder(e),r!==null&&W(r)}}let n=le(this.zXt);{let r=null;try{for(;ue(n);){let i=ce(n),o=this.nut;s(i).Attach(o)}}catch(i){throw r=N(i),i}finally{se(n),r!==null&&W(r)}}return this.nut}ThrowIfDone(){if(this.WV)throw I(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"The command list has already been submitted or disposed.",null,null)}ThrowIfInPass(){if((this.cN??null)!==null)throw I(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"This operation is not allowed while a render pass is open.",null,null)}Dispose(){if(!this.WV){this.WV=!0,this.cN?.End(),this.cN=null;let e=this.tI;(e??null)!==null&&(this.tI=null,s(this.Zo).ReturnEncoder(e))}}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},Tr=class t extends Ln{constructor(e,n,r){super(),w(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLRenderPass","[AwAUI.Render]AwAUI.Render.Rhi.GpuRenderPass","System.Object"],t.prototype,null,"AwAUI.Rhi.WebGL.WebGLRenderPass"),Ln.prototype.le.call(this),this._owner=e,this.tI=n,this.hl=r}tI=null;aut=!1;_owner=null;hl=null;EnsureOpen(){if(this.aut)throw I(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"The render pass has ended.",null,null)}SetPipeline(e,n){if(this.EnsureOpen(),e&&(e|0)!==4&&(e|0)!==10){let r=pr(52,1);yt(r,"The WebGL2 backend does not implement the "),_t(r,cr(e,Il)),yt(r," pipeline.");let i=hr(r);throw I(["System.NotSupportedException","System.SystemException","System.Exception","System.Object"],i??"Specified method is not supported.",null,null)}s(this.tI).SetPipeline(e,n)}SetTexture(e,n,r){this.EnsureOpen();let i=ye(n,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture"),o=this.tI,a=s(i).He();s(o).SetTexture(e,a,r)}SetBuffer(e,n){this.EnsureOpen();let r=A(n.get().qY(),"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLBuffer");if(r===null)throw I(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"The buffer was not created by this device.",null,"range");let i=this.tI,o=s(r).He(),a=n.get().Us(),l=n.get().Sn(),c=r.Hds(),f=r.Sn();s(i).SetBuffer(e,o,a,l,c,f)}SetUniforms(e,n){if(this.EnsureOpen(),(be(n)|0)>4096)throw I(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Uniform data is limited to 4 KB.",null,"data");let r=s(this.tI).AppendData(n,4),i=this.tI,o=be(n);s(i).SetUniforms(e,r,o)}DrawInstanced(e,n,r){this.EnsureOpen(),(e|0)>0&&(n|0)>0&&s(this.tI).Draw(e,n,r)}End(){this.aut||(this.aut=!0,s(this.tI).EndPass(),s(this._owner).PassEnded(this))}};b(new URL("./AwAUI/Rhi/WebGL/WebGLCommandList.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLCommandList",Mn.prototype,null,[],!1],["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLRenderPass",Tr.prototype,null,[],!1]],[],[],["../../Render/Rhi/GpuCommandList.js","../../Render/Rhi/GpuResources.js","./WebGLResources.js"],null);var fn=class t{constructor(e){w(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLCommandWriter","System.Object"],t.prototype,null,"AwAUI.Rhi.WebGL.WebGLCommandWriter"),this._buffer=F($(Uint8Array),16>=e?16:e,"System.Byte",null)}_buffer=null;Lt=0;qY(){return this._buffer}Sn(){return this.Lt}Clear(){this.Lt=0}Ensure(e){let n=this.Lt+e|0;if(n<=s(this._buffer).length)return;let r=s(this._buffer).length;for(;r<n;)r=r<=1073741823?r*2|0:n;Aa(z(this,"_buffer",Cl),r,"System.Byte[]",El)}WriteByte(e){this.Ensure(1);let n=this._buffer,r=this.Lt;this.Lt=r+1|0,gt(n,r,e|0,!1)}WriteInt32(e){this.Ensure(4),Yo.WriteInt32LittleEndian(Xt(this._buffer,this.Lt,4,null),e);let n=this.Lt;this.Lt=n+4|0}WriteFloat(e){this.WriteInt32(Mo.SingleToInt32Bits(e))}WriteBytes(e){if(!Fo(e)){this.Ensure(be(e)),fr(e,Xt(this._buffer,this.Lt,be(e),null));let n=this.Lt;this.Lt=n+be(e)|0}}Align(e){if((e|0)<=1)return this.Lt;let n=oa(this.Lt,e);if(!n)return this.Lt;let r=e-n|0;this.Ensure(r),Lo(Xt(this._buffer,this.Lt,r,null),0);let i=this.Lt;return this.Lt=i+r|0,this.Lt}Append(e,n){let r=this.Align(n);return this.WriteBytes(e),r}};function Cl(t,e){return G(t,e,()=>t[e],n=>{t[e]=n})}b(new URL("./AwAUI/Rhi/WebGL/WebGLCommandWriter.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLCommandWriter",fn.prototype,null,[],!1]],[],[],[],null);function El(t){return F($(Uint8Array),t,"System.Byte",null)}var mn=class{static FormatBgra=0;static FormatR8=0;static FormatRgba=0;static FormatRgba16F=0;static EncodeFormat(e){switch(e|0){case 0:return 0;case 1:return 1;case 2:return 2;case 3:return 3;default:throw I(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"format")}}static PackRows(e,n,r,i,o,a){let l=Lt(i,ft.BytesPerPixel(e)),c=(e|0)===1?1:0;for(let f=0;f<(o|0);f++){let u=Go(n,Math.imul(f,r),l);if(!c){s(a).WriteBytes(u);continue}for(let m=0;m<(i|0);m++){let p=m*4|0,d=te(u,p+2|0).get();s(a).WriteByte(d);let y=te(u,p+1|0).get();a.WriteByte(y);let S=te(u,p).get();a.WriteByte(S);let E=te(u,p+3|0).get();a.WriteByte(E)}}return Math.imul(l,o)}};b(new URL("./AwAUI/Rhi/WebGL/WebGLPixelConverter.js",import.meta.url).href,[],[],[],["../../Render/Rhi/GpuResources.js"],null);var xt=class t{constructor(){w(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLEncoder","System.Object"],t.prototype,null,"AwAUI.Rhi.WebGL.WebGLEncoder"),this.Qa=new fn(1024),this._data=new fn(4096)}Qa=null;_data=null;sut(){return s(this.Qa).qY()}lut(){return s(this.Qa).Sn()}Jds(){return s(this._data).qY()}Kds(){return s(this._data).Sn()}Reset(){s(this.Qa).Clear(),s(this._data).Clear()}AppendData(e,n){return s(this._data).Append(e,n)}Op(e){s(this.Qa).WriteByte(e)}CreateTexture(e,n,r,i,o){this.Op(1),s(this.Qa).WriteInt32(e),s(this.Qa).WriteInt32(n),s(this.Qa).WriteInt32(r);let a=this.Qa,l=mn.EncodeFormat(i);s(a).WriteByte(l),s(this.Qa).WriteByte(o),s(this.Qa).WriteByte((o&2)!==0&255)}DestroyTexture(e){this.Op(2),s(this.Qa).WriteInt32(e)}UploadTexture(e,n,r,i,o){s(this._data).Align(4);let a=s(this._data).Sn(),l=mn.PackRows(o,r,i,n.ge(),n.fe(),this._data);this.Op(3),s(this.Qa).WriteInt32(e);let c=this.Qa,f=n.we();s(c).WriteInt32(f);let u=this.Qa,m=n.Ue();s(u).WriteInt32(m);let p=this.Qa,d=n.ge();s(p).WriteInt32(d);let y=this.Qa,S=n.fe();s(y).WriteInt32(S),s(this.Qa).WriteInt32(a),s(this.Qa).WriteInt32(l)}CopyTexture(e,n,r,i,o){this.Op(4),s(this.Qa).WriteInt32(e);let a=this.Qa,l=n.we();s(a).WriteInt32(l);let c=this.Qa,f=n.Ue();s(c).WriteInt32(f);let u=this.Qa,m=n.ge();s(u).WriteInt32(m);let p=this.Qa,d=n.fe();s(p).WriteInt32(d),s(this.Qa).WriteInt32(r),s(this.Qa).WriteInt32(i),s(this.Qa).WriteInt32(o)}BeginPass(e,n,r,i,o){let a,l=t.Clamp01(o.Os());this.Op(5),s(this.Qa).WriteInt32(e),s(this.Qa).WriteInt32(n),s(this.Qa).WriteInt32(r);let c=this.Qa;switch(i|0){case 1:a=1;break;case 2:a=2;break;default:a=0}s(c).WriteByte(a);let f=this.Qa,u=Math.fround(t.Clamp01(o.$A())*l);s(f).WriteFloat(u);let m=this.Qa,p=Math.fround(t.Clamp01(o._m())*l);s(m).WriteFloat(p);let d=this.Qa,y=Math.fround(t.Clamp01(o.wr())*l);s(d).WriteFloat(y),s(this.Qa).WriteFloat(l)}static Clamp01(e){return e<0?0:e>1?1:e}EndPass(){this.Op(6)}SetPipeline(e,n){this.Op(7),s(this.Qa).WriteByte(e),s(this.Qa).WriteByte(n)}SetTexture(e,n,r){this.Op(9),s(this.Qa).WriteByte(e&255),s(this.Qa).WriteInt32(n),s(this.Qa).WriteByte(r)}SetBuffer(e,n,r,i,o,a){this.Op(10),s(this.Qa).WriteByte(e&255),s(this.Qa).WriteInt32(n),s(this.Qa).WriteInt32(r),s(this.Qa).WriteInt32(i),s(this.Qa).WriteInt32(o),s(this.Qa).WriteInt32(a)}SetUniforms(e,n,r){this.Op(11),s(this.Qa).WriteByte(e&255),s(this.Qa).WriteInt32(n),s(this.Qa).WriteInt32(r)}Draw(e,n,r){this.Op(12),s(this.Qa).WriteInt32(e),s(this.Qa).WriteInt32(n),s(this.Qa).WriteInt32(r)}Present(){this.Op(14)}ImportExternalTexture(e,n,r,i,o,a,l){this.Op(15),s(this.Qa).WriteInt32(e),s(this.Qa).WriteInt32(n),s(this.Qa).WriteInt32(r),s(this.Qa).WriteInt32(i);let c=this.Qa,f=mn.EncodeFormat(o);s(c).WriteByte(f),s(this.Qa).WriteByte(!!a&255),s(this.Qa).WriteByte(!!l&255)}};b(new URL("./AwAUI/Rhi/WebGL/WebGLEncoder.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLEncoder",xt.prototype,null,[],!1]],[],[],["./WebGLCommandWriter.js","./WebGLPixelConverter.js"],null);var Me=class t{static $storage$backing$TriangleMeshFragmentSource=null;static get $backing$TriangleMeshFragmentSource(){return t.ee(),t.$storage$backing$TriangleMeshFragmentSource}static set $backing$TriangleMeshFragmentSource(e){t.ee(),t.$storage$backing$TriangleMeshFragmentSource=e}static JXt=null;static get FragmentSource(){return t.ee(),t.JXt}static set FragmentSource(e){t.ee(),t.JXt=e}static KXt=null;static get PerspectiveFragmentSource(){return t.ee(),t.KXt}static set PerspectiveFragmentSource(e){t.ee(),t.KXt=e}static qXt=null;static get PerspectiveVertexSource(){return t.ee(),t.qXt}static set PerspectiveVertexSource(e){t.ee(),t.qXt=e}static $Xt=null;static get TriangleMeshVertexSource(){return t.ee(),t.$Xt}static set TriangleMeshVertexSource(e){t.ee(),t.$Xt=e}static eJt=null;static get VertexSource(){return t.ee(),t.eJt}static set VertexSource(e){t.ee(),t.eJt=e}static tJt(){return t.$backing$TriangleMeshFragmentSource}static BuildTriangleMeshFragmentSource(){return(ca(Te(`#version 300 es
precision highp float;
precision highp int;

uniform vec4 u_target;
uniform vec4 u_dst;
uniform vec2 u_targetSize;
uniform float u_flipY;
uniform highp sampler2D u_coverage;  // 槽位 0
uniform highp sampler2D u_clip;      // 槽位 2
uniform highp sampler2D u_dstTex;    // 槽位 3
uniform highp sampler2D u_clips;     // 槽位 4：GpuClipShape 数组（4 × N 的 RGBA32F）

in vec2 v_uv;
in vec2 v_edge;
flat in vec4 v_texClamp;
flat in vec4 v_clip;
flat in vec4 v_params;

out vec4 fragColor;

float rectCoverage(vec4 r, vec2 p)
{
    vec2 lo = max(p - 0.5, r.xy);
    vec2 hi = min(p + 0.5, r.zw);
    vec2 o = max(hi - lo, 0.0);
    return o.x * o.y;
}

float halfPlaneCoverage(vec2 n, float s)
{
    float a = max(abs(n.x), abs(n.y));
    float b = min(abs(n.x), abs(n.y));
    float h = 0.5 * (a + b);
    if (s >= h) return 1.0;
    if (s <= -h) return 0.0;
    float k = 0.5 * (a - b);
    if (abs(s) <= k || b < 1e-6) return clamp(0.5 + s / max(a, 1e-6), 0.0, 1.0);
    float t = h - abs(s);
    float corner = t * t / (2.0 * a * b);
    return s > 0.0 ? 1.0 - corner : corner;
}

vec2 cornerRadius(vec4 r, vec4 rx, vec4 ry, vec2 p, out bool left, out bool top)
{
    left = p.x < (r.x + r.z) * 0.5;
    top = p.y < (r.y + r.w) * 0.5;
    if (top) return left ? vec2(rx.x, ry.x) : vec2(rx.y, ry.y);
    return left ? vec2(rx.w, ry.w) : vec2(rx.z, ry.z);
}

float roundRectCoverage(vec4 r, vec4 rx, vec4 ry, vec2 p)
{
    float base = rectCoverage(r, p);
    if (base <= 0.0) return 0.0;
    bool left, top;
    vec2 rad = cornerRadius(r, rx, ry, p, left, top);
    if (rad.x <= 0.0 || rad.y <= 0.0) return base;
    vec2 c = vec2(left ? r.x + rad.x : r.z - rad.x, top ? r.y + rad.y : r.w - rad.y);
    vec2 o = p - c;
    o = vec2(left ? -o.x : o.x, top ? -o.y : o.y);
    if (o.x <= 0.0 || o.y <= 0.0) return base;
    vec2 g = o / (rad * rad);
    float k1 = length(o / rad);
    float k2 = length(g);
    if (k2 <= 0.0) return base;
    float dist = k1 * (k1 - 1.0) / k2;
    vec2 n = g / k2;
    return min(base, halfPlaneCoverage(n, -dist));
}

float hardLight(float cs, float cb) { return cs <= 0.5 ? cb * 2.0 * cs : cb + (2.0 * cs - 1.0) - cb * (2.0 * cs - 1.0); }

float softLight(float cs, float cb)
{
    if (cs <= 0.5) return cb - (1.0 - 2.0 * cs) * cb * (1.0 - cb);
    float d = cb <= 0.25 ? ((16.0 * cb - 12.0) * cb + 4.0) * cb : sqrt(cb);
    return cb + (2.0 * cs - 1.0) * (d - cb);
}

float luminosity(vec3 c) { return 0.3 * c.x + 0.59 * c.y + 0.11 * c.z; }
float saturation(vec3 c) { return max(c.x, max(c.y, c.z)) - min(c.x, min(c.y, c.z)); }

vec3 clipColor(vec3 c)
{
    float l = luminosity(c);
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (n < 0.0) c = vec3(l) + (c - vec3(l)) * (l / (l - n));
    if (x > 1.0) c = vec3(l) + (c - vec3(l)) * ((1.0 - l) / (x - l));
    return c;
}

vec3 setLuminosity(vec3 c, float l) { return clipColor(c + vec3(l - luminosity(c))); }

vec3 setSaturation(vec3 c, float s)
{
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (!(x > n)) return vec3(0.0);
    float k = s / (x - n);
    return vec3(c.x == n ? 0.0 : (c.x == x ? s : (c.x - n) * k),
                c.y == n ? 0.0 : (c.y == x ? s : (c.y - n) * k),
                c.z == n ? 0.0 : (c.z == x ? s : (c.z - n) * k));
}

vec3 nonSeparable(vec3 cs, vec3 cb, uint mode)
{
    if (mode == 17u) return setLuminosity(setSaturation(cs, saturation(cb)), luminosity(cb));
    if (mode == 18u) return setLuminosity(setSaturation(cb, saturation(cs)), luminosity(cb));
    if (mode == 19u) return setLuminosity(cs, luminosity(cb));
    return setLuminosity(cb, luminosity(cs));
}

float blendChannel(float cs, float cb, float sa, float da, uint mode)
{
    float Cs = sa > 0.0 ? cs / sa : 0.0;
    float Cb = da > 0.0 ? cb / da : 0.0;
    float b;
    switch (mode) {
        case 6u: b = Cs * Cb; break;
        case 7u: b = Cs + Cb - Cs * Cb; break;
        case 8u: b = hardLight(Cb, Cs); break;
        case 9u: b = min(Cs, Cb); break;
        case 10u: b = max(Cs, Cb); break;
        case 11u: b = Cb <= 0.0 ? 0.0 : (Cs >= 1.0 ? 1.0 : min(1.0, Cb / (1.0 - Cs))); break;
        case 12u: b = Cb >= 1.0 ? 1.0 : (Cs <= 0.0 ? 0.0 : 1.0 - min(1.0, (1.0 - Cb) / Cs)); break;
        case 13u: b = hardLight(Cs, Cb); break;
        case 14u: b = softLight(Cs, Cb); break;
        case 15u: b = abs(Cs - Cb); break;
        case 16u: b = Cs + Cb - 2.0 * Cs * Cb; break;
        default: b = Cs; break;
    }
    return cs * (1.0 - da) + cb * (1.0 - sa) + sa * da * b;
}

vec4 blendModes(vec4 s, vec4 d, uint mode)
{
    switch (mode) {
        case 0u: return s + d * (1.0 - s.w);
        case 1u: return s;
        case 2u: return vec4(0.0);
        case 3u: return d * s.w;
        case 4u: return d * (1.0 - s.w);
        case 5u: return min(vec4(1.0), s + d);
        case 21u: return s * d.w;
        case 22u: return s * (1.0 - d.w);
        case 23u: return s * d.w + d * (1.0 - s.w);
        case 24u: return d + s * (1.0 - d.w);
        case 25u: return d * s.w + s * (1.0 - d.w);
        case 26u: return s * (1.0 - d.w) + d * (1.0 - s.w);
        default: break;
    }
    float sa = s.w, da = d.w;
    if (mode >= 17u && mode <= 20u) {
        vec3 Cs = vec3(sa > 0.0 ? s.x / sa : 0.0, sa > 0.0 ? s.y / sa : 0.0, sa > 0.0 ? s.z / sa : 0.0);
        vec3 Cb = vec3(da > 0.0 ? d.x / da : 0.0, da > 0.0 ? d.y / da : 0.0, da > 0.0 ? d.z / da : 0.0);
        vec3 b = nonSeparable(Cs, Cb, mode);
        return vec4(s.xyz * (1.0 - da) + d.xyz * (1.0 - sa) + (sa * da) * b, sa + da - sa * da);
    }
    return vec4(blendChannel(s.x, d.x, sa, da, mode),
                blendChannel(s.y, d.y, sa, da, mode),
                blendChannel(s.z, d.z, sa, da, mode),
                sa + da - sa * da);
}

void main()
{
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));

    vec2 lo = v_texClamp.xy, hi = v_texClamp.zw;
    uint flags = uint(v_params.z + 0.5);
    vec4 src;
    if ((flags & 1u) == 0u) {
        src = texelFetch(u_coverage, ivec2(clamp(floor(v_uv), lo, hi)), 0);
    } else {
        vec2 f = v_uv - 0.5;
        vec2 i0 = floor(f);
        vec2 t = clamp(f - i0, 0.0, 1.0);
        ivec2 a = ivec2(clamp(i0, lo, hi));
        ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
        vec4 c00 = texelFetch(u_coverage, ivec2(a.x, a.y), 0);
        vec4 c10 = texelFetch(u_coverage, ivec2(b.x, a.y), 0);
        vec4 c01 = texelFetch(u_coverage, ivec2(a.x, b.y), 0);
        vec4 c11 = texelFetch(u_coverage, ivec2(b.x, b.y), 0);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        src = top + (bottom - top) * t.y;
    }
    if ((flags & 2u) != 0u) {
        src.rgb *= src.a;
    }

    float cov = v_params.x;
    if (v_params.w != 0.0) {
        vec2 edgeDist = min(v_edge, vec2(1.0) - v_edge);
        vec2 fw = max(fwidth(v_edge), vec2(1e-6));
        vec2 ea = clamp(edgeDist / fw + 0.5, 0.0, 1.0);
        cov *= ea.x * ea.y;
    }

    if (v_clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(v_clip.xy), 0).r;
    if (v_clip.w != 0.0) {
        int idx = int(v_clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

    uint blend = uint(v_params.y + 0.5);
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
}`,0,sa(`#version 300 es
precision highp float;
precision highp int;

uniform vec4 u_target;
uniform vec4 u_dst;
uniform vec2 u_targetSize;
uniform float u_flipY;
uniform highp sampler2D u_coverage;  // 槽位 0
uniform highp sampler2D u_clip;      // 槽位 2
uniform highp sampler2D u_dstTex;    // 槽位 3
uniform highp sampler2D u_clips;     // 槽位 4：GpuClipShape 数组（4 × N 的 RGBA32F）

in vec2 v_uv;
in vec2 v_edge;
flat in vec4 v_texClamp;
flat in vec4 v_clip;
flat in vec4 v_params;

out vec4 fragColor;

float rectCoverage(vec4 r, vec2 p)
{
    vec2 lo = max(p - 0.5, r.xy);
    vec2 hi = min(p + 0.5, r.zw);
    vec2 o = max(hi - lo, 0.0);
    return o.x * o.y;
}

float halfPlaneCoverage(vec2 n, float s)
{
    float a = max(abs(n.x), abs(n.y));
    float b = min(abs(n.x), abs(n.y));
    float h = 0.5 * (a + b);
    if (s >= h) return 1.0;
    if (s <= -h) return 0.0;
    float k = 0.5 * (a - b);
    if (abs(s) <= k || b < 1e-6) return clamp(0.5 + s / max(a, 1e-6), 0.0, 1.0);
    float t = h - abs(s);
    float corner = t * t / (2.0 * a * b);
    return s > 0.0 ? 1.0 - corner : corner;
}

vec2 cornerRadius(vec4 r, vec4 rx, vec4 ry, vec2 p, out bool left, out bool top)
{
    left = p.x < (r.x + r.z) * 0.5;
    top = p.y < (r.y + r.w) * 0.5;
    if (top) return left ? vec2(rx.x, ry.x) : vec2(rx.y, ry.y);
    return left ? vec2(rx.w, ry.w) : vec2(rx.z, ry.z);
}

float roundRectCoverage(vec4 r, vec4 rx, vec4 ry, vec2 p)
{
    float base = rectCoverage(r, p);
    if (base <= 0.0) return 0.0;
    bool left, top;
    vec2 rad = cornerRadius(r, rx, ry, p, left, top);
    if (rad.x <= 0.0 || rad.y <= 0.0) return base;
    vec2 c = vec2(left ? r.x + rad.x : r.z - rad.x, top ? r.y + rad.y : r.w - rad.y);
    vec2 o = p - c;
    o = vec2(left ? -o.x : o.x, top ? -o.y : o.y);
    if (o.x <= 0.0 || o.y <= 0.0) return base;
    vec2 g = o / (rad * rad);
    float k1 = length(o / rad);
    float k2 = length(g);
    if (k2 <= 0.0) return base;
    float dist = k1 * (k1 - 1.0) / k2;
    vec2 n = g / k2;
    return min(base, halfPlaneCoverage(n, -dist));
}

float hardLight(float cs, float cb) { return cs <= 0.5 ? cb * 2.0 * cs : cb + (2.0 * cs - 1.0) - cb * (2.0 * cs - 1.0); }

float softLight(float cs, float cb)
{
    if (cs <= 0.5) return cb - (1.0 - 2.0 * cs) * cb * (1.0 - cb);
    float d = cb <= 0.25 ? ((16.0 * cb - 12.0) * cb + 4.0) * cb : sqrt(cb);
    return cb + (2.0 * cs - 1.0) * (d - cb);
}

float luminosity(vec3 c) { return 0.3 * c.x + 0.59 * c.y + 0.11 * c.z; }
float saturation(vec3 c) { return max(c.x, max(c.y, c.z)) - min(c.x, min(c.y, c.z)); }

vec3 clipColor(vec3 c)
{
    float l = luminosity(c);
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (n < 0.0) c = vec3(l) + (c - vec3(l)) * (l / (l - n));
    if (x > 1.0) c = vec3(l) + (c - vec3(l)) * ((1.0 - l) / (x - l));
    return c;
}

vec3 setLuminosity(vec3 c, float l) { return clipColor(c + vec3(l - luminosity(c))); }

vec3 setSaturation(vec3 c, float s)
{
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (!(x > n)) return vec3(0.0);
    float k = s / (x - n);
    return vec3(c.x == n ? 0.0 : (c.x == x ? s : (c.x - n) * k),
                c.y == n ? 0.0 : (c.y == x ? s : (c.y - n) * k),
                c.z == n ? 0.0 : (c.z == x ? s : (c.z - n) * k));
}

vec3 nonSeparable(vec3 cs, vec3 cb, uint mode)
{
    if (mode == 17u) return setLuminosity(setSaturation(cs, saturation(cb)), luminosity(cb));
    if (mode == 18u) return setLuminosity(setSaturation(cb, saturation(cs)), luminosity(cb));
    if (mode == 19u) return setLuminosity(cs, luminosity(cb));
    return setLuminosity(cb, luminosity(cs));
}

float blendChannel(float cs, float cb, float sa, float da, uint mode)
{
    float Cs = sa > 0.0 ? cs / sa : 0.0;
    float Cb = da > 0.0 ? cb / da : 0.0;
    float b;
    switch (mode) {
        case 6u: b = Cs * Cb; break;
        case 7u: b = Cs + Cb - Cs * Cb; break;
        case 8u: b = hardLight(Cb, Cs); break;
        case 9u: b = min(Cs, Cb); break;
        case 10u: b = max(Cs, Cb); break;
        case 11u: b = Cb <= 0.0 ? 0.0 : (Cs >= 1.0 ? 1.0 : min(1.0, Cb / (1.0 - Cs))); break;
        case 12u: b = Cb >= 1.0 ? 1.0 : (Cs <= 0.0 ? 0.0 : 1.0 - min(1.0, (1.0 - Cb) / Cs)); break;
        case 13u: b = hardLight(Cs, Cb); break;
        case 14u: b = softLight(Cs, Cb); break;
        case 15u: b = abs(Cs - Cb); break;
        case 16u: b = Cs + Cb - 2.0 * Cs * Cb; break;
        default: b = Cs; break;
    }
    return cs * (1.0 - da) + cb * (1.0 - sa) + sa * da * b;
}

vec4 blendModes(vec4 s, vec4 d, uint mode)
{
    switch (mode) {
        case 0u: return s + d * (1.0 - s.w);
        case 1u: return s;
        case 2u: return vec4(0.0);
        case 3u: return d * s.w;
        case 4u: return d * (1.0 - s.w);
        case 5u: return min(vec4(1.0), s + d);
        case 21u: return s * d.w;
        case 22u: return s * (1.0 - d.w);
        case 23u: return s * d.w + d * (1.0 - s.w);
        case 24u: return d + s * (1.0 - d.w);
        case 25u: return d * s.w + s * (1.0 - d.w);
        case 26u: return s * (1.0 - d.w) + d * (1.0 - s.w);
        default: break;
    }
    float sa = s.w, da = d.w;
    if (mode >= 17u && mode <= 20u) {
        vec3 Cs = vec3(sa > 0.0 ? s.x / sa : 0.0, sa > 0.0 ? s.y / sa : 0.0, sa > 0.0 ? s.z / sa : 0.0);
        vec3 Cb = vec3(da > 0.0 ? d.x / da : 0.0, da > 0.0 ? d.y / da : 0.0, da > 0.0 ? d.z / da : 0.0);
        vec3 b = nonSeparable(Cs, Cb, mode);
        return vec4(s.xyz * (1.0 - da) + d.xyz * (1.0 - sa) + (sa * da) * b, sa + da - sa * da);
    }
    return vec4(blendChannel(s.x, d.x, sa, da, mode),
                blendChannel(s.y, d.y, sa, da, mode),
                blendChannel(s.z, d.z, sa, da, mode),
                sa + da - sa * da);
}

void main()
{
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));

    vec2 lo = v_texClamp.xy, hi = v_texClamp.zw;
    uint flags = uint(v_params.z + 0.5);
    vec4 src;
    if ((flags & 1u) == 0u) {
        src = texelFetch(u_coverage, ivec2(clamp(floor(v_uv), lo, hi)), 0);
    } else {
        vec2 f = v_uv - 0.5;
        vec2 i0 = floor(f);
        vec2 t = clamp(f - i0, 0.0, 1.0);
        ivec2 a = ivec2(clamp(i0, lo, hi));
        ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
        vec4 c00 = texelFetch(u_coverage, ivec2(a.x, a.y), 0);
        vec4 c10 = texelFetch(u_coverage, ivec2(b.x, a.y), 0);
        vec4 c01 = texelFetch(u_coverage, ivec2(a.x, b.y), 0);
        vec4 c11 = texelFetch(u_coverage, ivec2(b.x, b.y), 0);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        src = top + (bottom - top) * t.y;
    }
    if ((flags & 2u) != 0u) {
        src.rgb *= src.a;
    }

    float cov = v_params.x;
    if (v_params.w != 0.0) {
        vec2 edgeDist = min(v_edge, vec2(1.0) - v_edge);
        vec2 fw = max(fwidth(v_edge), vec2(1e-6));
        vec2 ea = clamp(edgeDist / fw + 0.5, 0.0, 1.0);
        cov *= ea.x * ea.y;
    }

    if (v_clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(v_clip.xy), 0).r;
    if (v_clip.w != 0.0) {
        int idx = int(v_clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

    uint blend = uint(v_params.y + 0.5);
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
}`,"void main()",4)),`uniform highp sampler2D u_coverage;  // 槽位 0
uniform highp sampler2D u_clip;      // 槽位 2
uniform highp sampler2D u_dstTex;    // 槽位 3
uniform highp sampler2D u_clips;     // 槽位 4：GpuClipShape 数组（4 × N 的 RGBA32F）

in vec2 v_uv;
in vec2 v_edge;`,`uniform highp sampler2D u_lut;       // 槽位 1
uniform highp sampler2D u_clip;      // 槽位 2
uniform highp sampler2D u_dstTex;    // 槽位 3
uniform highp sampler2D u_clips;     // 槽位 4：GpuClipShape 数组（4 × N 的 RGBA32F）

in vec4 v_color;
in vec2 v_uv;`,4)??"")+`void main()
{
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));

    uint flags = uint(v_params.z + 0.5);
    vec4 src = v_color;
    if ((flags & 1u) != 0u) {
        vec2 lo = v_texClamp.xy, hi = v_texClamp.zw;
        vec4 texel;
        if ((flags & 2u) == 0u) {
            texel = texelFetch(u_lut, ivec2(clamp(floor(v_uv), lo, hi)), 0);
        } else {
            vec2 f = v_uv - 0.5;
            vec2 i0 = floor(f);
            vec2 t = clamp(f - i0, 0.0, 1.0);
            ivec2 a = ivec2(clamp(i0, lo, hi));
            ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
            vec4 c00 = texelFetch(u_lut, ivec2(a.x, a.y), 0);
            vec4 c10 = texelFetch(u_lut, ivec2(b.x, a.y), 0);
            vec4 c01 = texelFetch(u_lut, ivec2(a.x, b.y), 0);
            vec4 c11 = texelFetch(u_lut, ivec2(b.x, b.y), 0);
            vec4 top = c00 + (c10 - c00) * t.x;
            vec4 bottom = c01 + (c11 - c01) * t.x;
            texel = top + (bottom - top) * t.y;
        }
        src *= texel;
    }
    src = clamp(src, vec4(0.0), vec4(1.0));

    float cov = v_params.x;
    if (v_clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(v_clip.xy), 0).r;
    if (v_clip.w != 0.0) {
        int idx = int(v_clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

    uint blend = uint(v_params.y + 0.5);
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
}`}};b(new URL("./AwAUI/Rhi/WebGL/WebGLShaderSources.js",import.meta.url).href,[],[],[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLShaderSources",Me,[["$backing$TriangleMeshFragmentSource","$storage$backing$TriangleMeshFragmentSource",!1]]]],[],()=>{Me.ee=()=>{Me.ee=()=>{};try{je(new URL("./AwAUI/Rhi/WebGL/WebGLShaderSources.js",import.meta.url).href,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLShaderSources",()=>{Me.$backing$TriangleMeshFragmentSource=Me.BuildTriangleMeshFragmentSource()})}catch(t){let e=Qe("[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLShaderSources",t);throw Me.ee=()=>{throw e},e}}});var qn=class t extends kn{constructor(e,n){super(),w(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLSwapchain","[AwAUI.Render]AwAUI.Render.Rhi.GpuSwapchain","[AwAUI.Render]AwAUI.Render.Rhi.GpuResource","System.IDisposable","System.Object"],t.prototype,null,"AwAUI.Rhi.WebGL.WebGLSwapchain",["_size"]),kn.prototype.le.call(this),this.Zo=e;let r=h(n);this._size=h(r,this._size)}Zo=null;_size=new _e;EC=null;Ht(){return h(this._size)}xi(){return 0}Resize(e){let n=h(e);this._size=h(n,this._size)}AcquireNextTexture(){if(this._size.qe()||s(this.Zo).qds())return null;if(!((this.EC??null)!==null&&(s(this.EC).ge()|0)===(this._size.ge()|0)&&(s(this.EC).fe()|0)===(this._size.fe()|0))){let e=this.EC;(e??null)===null||e.Dispose();let n=new zt(this.Zo,0,this._size.ge(),this._size.fe(),0,3,0,0,0,0);this.EC=n}return this.EC}Release(){let e=this.EC;(e??null)===null||e.Dispose(),this.EC=null}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}};b(new URL("./AwAUI/Rhi/WebGL/WebGLSwapchain.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLSwapchain",qn.prototype,null,[],!1]],[],[],["../../Pixels.js","../../Render/Rhi/GpuResources.js","./WebGLResources.js"],null);var Ul={type:"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuHandleKind",width:8,unsigned:!0,flags:!1,names:["None","DxgiNtHandle","DxgiGlobalHandle","IOSurface","DmaBufFd","VulkanOpaqueFd","HardwareBuffer","WebCanvasHandle"],values:[0n,1n,2n,3n,4n,5n,6n,7n],format:ge},Dl={type:"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuSyncKind",width:8,unsigned:!0,flags:!1,names:["None","DxgiKeyedMutex","MetalSharedEvent","ExternalSemaphore","ImplicitSameQueue"],values:[0n,1n,2n,3n,4n],format:ge},jt=class t extends Pn{constructor(e,n){super(),w(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice","[AwAUI.Render]AwAUI.Render.Rhi.GpuDevice","System.IDisposable","System.Object"],t.prototype,null,"AwAUI.Rhi.WebGL.WebGLDevice"),this.A0e=zo("System.Collections.Generic.HashSet<[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture>",null),this.rne=he("System.Collections.Generic.List<[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture>",null),this.one=he("System.Collections.Generic.List<System.Int32>","System.Int32"),this.iHe=new xt,this.rHe=new xt,this.Pye=new xt,this.Lye=ae("System.Byte[]",Ha),this.iut=1,this.rut=1,Pn.prototype.le.call(this),this.u0e=e|0;let r=new Wt((n|0)<=0?4096:n,0,0,0,0,1,0,0);r.tut(1),this.oHe=r,Be.Register(e,this)}DeviceRestored=null;u0e=0;oHe=null;Lye=null;er=!1;rHe=null;_ye=0;AHe=!1;kye=!1;aBe=!1;rut=0;iut=0;rne=null;one=null;iHe=null;Pye=null;A0e=null;static TryCreateAsync(e,n,r,i,o){return Ee((function*(){if((e|0)<=0)return null;let a=new t(e,0);{let l=D(c=>{try{if((()=>{let f=A(c,"System.Exception");return f!==null&&A(f,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let c=J(ie(Vi(),1));if(!ee(c)){let d=c;C(l);try{yield d}finally{Oe(l,l)}}if(Z(c),a.AHe=!0,!Yi(e,`#version 300 es
precision highp float;
precision highp int;

// GpuQuadInstance（176 字节）的字段，按 16 字节步长作为实例属性（每实例 11 个四元组）
layout(location = 0) in vec4 a_bounds;
layout(location = 1) in vec4 a_shape;
layout(location = 2) in vec4 a_radiiX;
layout(location = 3) in vec4 a_radiiY;
layout(location = 4) in vec4 a_color;
layout(location = 5) in vec4 a_paint0;
layout(location = 6) in vec4 a_paint1;
layout(location = 7) in vec4 a_tex;
layout(location = 8) in vec4 a_clip;
layout(location = 9) in vec4 a_extra;
layout(location = 10) in uvec4 a_kinds;

uniform vec4 u_target; // xy = 附件左上角设备像素，zw = 2 / 宽、2 / 高
uniform float u_flipY; // 1 = 默认帧缓冲（canvas 显示需要 y 翻转），0 = 纹理（存储行号即左上原点行号）

flat out vec4 v_shape;
flat out vec4 v_radiiX;
flat out vec4 v_radiiY;
flat out vec4 v_color;
flat out vec4 v_paint0;
flat out vec4 v_paint1;
flat out vec4 v_tex;
flat out vec4 v_clip;
flat out vec4 v_extra;
flat out uvec4 v_kinds;

void main()
{
    float x = ((gl_VertexID & 1) != 0) ? a_bounds.z : a_bounds.x;
    float y = ((gl_VertexID & 2) != 0) ? a_bounds.w : a_bounds.y;
    float ndcY = (y - u_target.y) * u_target.w - 1.0;
    if (u_flipY != 0.0) ndcY = -ndcY;
    gl_Position = vec4((x - u_target.x) * u_target.z - 1.0, ndcY, 0.0, 1.0);
    v_shape = a_shape;
    v_radiiX = a_radiiX;
    v_radiiY = a_radiiY;
    v_color = a_color;
    v_paint0 = a_paint0;
    v_paint1 = a_paint1;
    v_tex = a_tex;
    v_clip = a_clip;
    v_extra = a_extra;
    v_kinds = a_kinds;
}`,`#version 300 es
// awaui-webgl.js 按批次选用 0（完整）、1（纯色）、2（含位图）、3（混合）、
// 4（滤镜）、5（Src 图层合成）或 6（渐变、无混合）。
#define AWAUI_SIMPLE 0
#define AWAUI_BLEND (AWAUI_SIMPLE == 0 || AWAUI_SIMPLE == 3)
#define AWAUI_PAINT (AWAUI_BLEND || AWAUI_SIMPLE == 6)
precision highp float;
precision highp int;

struct QuadInstance {
    vec4 bounds;
    vec4 shape;
    vec4 radiiX;
    vec4 radiiY;
    vec4 color;
    vec4 paint0;
    vec4 paint1;
    vec4 tex;
    vec4 clip;
    vec4 extra;
    uvec4 kinds;
};

uniform vec4 u_target;
uniform vec4 u_dst;
uniform vec2 u_targetSize;      // 附件的设备像素尺寸（附件的存储行 0 在左下）
uniform float u_flipY;          // 1 = 默认帧缓冲（gl_FragCoord 是翻转的），0 = 纹理
uniform highp sampler2D u_coverage;  // 槽位 0
#if (AWAUI_SIMPLE >= 1 && AWAUI_SIMPLE <= 3) || AWAUI_SIMPLE == 6
// 蒙版与离屏图层都来自逻辑槽位 0；未读的采样器保留各自的纹理格式。
uniform highp sampler2D u_layer;
#else
#define u_layer u_coverage
#endif
uniform highp sampler2D u_lut;       // 槽位 1
uniform highp sampler2D u_clip;      // 槽位 2
uniform highp sampler2D u_dstTex;    // 槽位 3
uniform highp sampler2D u_clips;     // 槽位 4：GpuClipShape 数组（4 × N 的 RGBA32F）

flat in vec4 v_shape;
flat in vec4 v_radiiX;
flat in vec4 v_radiiY;
flat in vec4 v_color;
flat in vec4 v_paint0;
flat in vec4 v_paint1;
flat in vec4 v_tex;
flat in vec4 v_clip;
flat in vec4 v_extra;
flat in uvec4 v_kinds;

out vec4 fragColor;

// ---------------------------------------------------------------- 覆盖率

// 像素 [p-0.5, p+0.5]² 与矩形 r 的重叠面积（与软件后端 FillRect 相同）
float rectCoverage(vec4 r, vec2 p)
{
    vec2 lo = max(p - 0.5, r.xy);
    vec2 hi = min(p + 0.5, r.zw);
    vec2 o = max(hi - lo, 0.0);
    return o.x * o.y;
}

// 单位像素被半平面 { x : n·(x − c) ≤ s } 覆盖的精确面积；n 为单位向量，s 为像素中心到边界的有符号距离（内部为正）
float halfPlaneCoverage(vec2 n, float s)
{
    float a = max(abs(n.x), abs(n.y));
    float b = min(abs(n.x), abs(n.y));
    float h = 0.5 * (a + b);
    if (s >= h) return 1.0;
    if (s <= -h) return 0.0;
    float k = 0.5 * (a - b);
    if (abs(s) <= k || b < 1e-6) return clamp(0.5 + s / max(a, 1e-6), 0.0, 1.0);
    float t = h - abs(s);
    float corner = t * t / (2.0 * a * b);
    return s > 0.0 ? 1.0 - corner : corner;
}

vec2 cornerRadius(vec4 r, vec4 rx, vec4 ry, vec2 p, out bool left, out bool top)
{
    left = p.x < (r.x + r.z) * 0.5;
    top = p.y < (r.y + r.w) * 0.5;
    if (top) return left ? vec2(rx.x, ry.x) : vec2(rx.y, ry.y);
    return left ? vec2(rx.w, ry.w) : vec2(rx.z, ry.z);
}

float roundRectCoverage(vec4 r, vec4 rx, vec4 ry, vec2 p)
{
    float base = rectCoverage(r, p);
    if (base <= 0.0) return 0.0;
    bool left, top;
    vec2 rad = cornerRadius(r, rx, ry, p, left, top);
    if (rad.x <= 0.0 || rad.y <= 0.0) return base;
    vec2 c = vec2(left ? r.x + rad.x : r.z - rad.x, top ? r.y + rad.y : r.w - rad.y);
    vec2 o = p - c;
    o = vec2(left ? -o.x : o.x, top ? -o.y : o.y);   // 指向角外为正
    if (o.x <= 0.0 || o.y <= 0.0) return base;
    // 到椭圆的近似有符号距离（圆时精确）与法线
    vec2 g = o / (rad * rad);
    float k1 = length(o / rad);
    float k2 = length(g);
    if (k2 <= 0.0) return base;
    float dist = k1 * (k1 - 1.0) / k2;
    vec2 n = g / k2;
    return min(base, halfPlaneCoverage(n, -dist));
}

float applyAliasing(float cov, uint paintBits)
{
    return (paintBits & 256u) != 0u ? (cov >= 0.5 ? 1.0 : 0.0) : cov;
}

// ---------------------------------------------------------------- 阴影（解析高斯模糊）

// Abramowitz–Stegun 7.1.26，最大误差 1.5e-7
float erfApprox(float x)
{
    float a = abs(x);
    float t = 1.0 / (1.0 + 0.3275911 * a);
    float y = 1.0 - (((((1.061405429 * t - 1.453152027) * t) + 1.421413741) * t - 0.284496736) * t + 0.254829592) * t * exp(-a * a);
    return x < 0.0 ? -y : y;
}

// 标准差 sigma 的高斯分布在 (-inf, x] 上的积分
float gaussCdf(float x, float sigma)
{
    return 0.5 + 0.5 * erfApprox(x * (0.70710678 / sigma));
}

// 圆角矩形在高度 y 处的水平范围
vec2 roundRectSpan(vec4 r, vec4 rx, vec4 ry, float y)
{
    float l = r.x, rr = r.z;
    if (rx.x > 0.0 && ry.x > 0.0 && y < r.y + ry.x) {
        float d = (r.y + ry.x - y) / ry.x;
        l = r.x + rx.x * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    } else if (rx.w > 0.0 && ry.w > 0.0 && y > r.w - ry.w) {
        float d = (y - (r.w - ry.w)) / ry.w;
        l = r.x + rx.w * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    }
    if (rx.y > 0.0 && ry.y > 0.0 && y < r.y + ry.y) {
        float d = (r.y + ry.y - y) / ry.y;
        rr = r.z - rx.y * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    } else if (rx.z > 0.0 && ry.z > 0.0 && y > r.w - ry.z) {
        float d = (y - (r.w - ry.z)) / ry.z;
        rr = r.z - rx.z * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    }
    return vec2(l, rr);
}

// [y0, y1] 上按 n 段分段常数积分：∑ 横向覆盖(y_k) · 纵向高斯权重
float blurBand(vec4 r, vec4 rx, vec4 ry, float sigma, vec2 p, float y0, float y1, int n)
{
    if (y1 <= y0) return 0.0;
    float step = (y1 - y0) / float(n);
    float sum = 0.0;
    float prev = gaussCdf(p.y - y0, sigma);
    for (int i = 0; i < n; i++) {
        float ya = y0 + step * float(i);
        float yb = ya + step;
        float next = gaussCdf(p.y - yb, sigma);
        vec2 span = roundRectSpan(r, rx, ry, 0.5 * (ya + yb));
        float h = gaussCdf(p.x - span.x, sigma) - gaussCdf(p.x - span.y, sigma);
        sum += h * (prev - next);
        prev = next;
    }
    return sum;
}

// 圆角矩形覆盖率与各向同性高斯核的卷积：直边部分在 y 方向精确积分，圆角带按分段常数积分
float blurredRoundRect(vec4 r, vec4 rx, vec4 ry, float sigma, vec2 p)
{
    float reach = 4.0 * sigma;
    float y0 = max(r.y, p.y - reach), y1 = min(r.w, p.y + reach);
    if (y1 <= y0) return 0.0;
    // 离左右两侧的圆角列都超过 4σ：横向因子恒为 1，只剩纵向的闭式积分
    if (p.x - reach > r.x + max(rx.x, rx.w) && p.x + reach < r.z - max(rx.y, rx.z))
        return clamp(gaussCdf(p.y - r.y, sigma) - gaussCdf(p.y - r.w, sigma), 0.0, 1.0);
    float m0 = min(r.y + max(ry.x, ry.y), r.w);
    float m1 = max(r.w - max(ry.z, ry.w), m0);
    float sum = 0.0;
    sum += blurBand(r, rx, ry, sigma, p, y0, min(y1, m0), 12);
    float a = max(y0, m0), b = min(y1, m1);
    if (b > a) {
        float h = gaussCdf(p.x - r.x, sigma) - gaussCdf(p.x - r.z, sigma);
        sum += h * (gaussCdf(p.y - a, sigma) - gaussCdf(p.y - b, sigma));
    }
    sum += blurBand(r, rx, ry, sigma, p, max(y0, m1), y1, 12);
    return clamp(sum, 0.0, 1.0);
}

float shadowShape(QuadInstance q, vec2 p)
{
    float sigma = q.extra.x;
    return sigma < 0.3 ? roundRectCoverage(q.shape, q.radiiX, q.radiiY, p)
                       : blurredRoundRect(q.shape, q.radiiX, q.radiiY, sigma, p);
}

#if AWAUI_PAINT
// ---------------------------------------------------------------- 画刷

float applySpread(float t, uint spread)
{
    if (spread == 1u) return t - floor(t);
    if (spread == 2u) {
        // GLSL ES 3.00 没有 fmod（ANGLE 也拒绝它）；mod 正好是 d 上的 [0, d) 回绕，
        // 与 Metal 的 fmod 加负值补偿等价。
        float m = mod(t, 2.0);
        return m > 1.0 ? 2.0 - m : m;
    }
    return clamp(t, 0.0, 1.0);
}

// 双点锥形渐变（QuadPaint.TwoPointConical）：取 r0 + t·dr ≥ 0 的最大根；无解返回 false（像素透明）。
// 不用 NaN 表示无解：着色器按快速数学编译，NaN 的比较与 isnan 不可靠。
bool twoPointConical(vec2 q, vec4 e, float a, out float t)
{
    float b = dot(q, e.xy) + e.z * e.w;
    float c = dot(q, q) - e.z * e.z;
    if (abs(a) < 1e-5) {
        if (b == 0.0) return false;
        t = c / (2.0 * b);
        return e.z + t * e.w >= 0.0;
    }
    float disc = b * b - a * c;
    if (disc < 0.0) return false;
    float sq = sqrt(disc);
    float t1 = (b + sq) / a, t2 = (b - sq) / a;
    float hi = max(t1, t2), lo = min(t1, t2);
    if (e.z + hi * e.w >= 0.0) { t = hi; return true; }
    if (e.z + lo * e.w >= 0.0) { t = lo; return true; }
    return false;
}

vec4 gradientColor(QuadInstance q, vec2 p, uint kind, uint spread, sampler2D lut)
{
    vec3 hp = vec3(p, 1.0);
    float qx = dot(q.paint0.xyz, hp);
    float t;
    if (kind == 1u) {
        t = applySpread(qx, spread);
    } else if (kind == 2u) {
        float qy = dot(q.paint1.xyz, hp);
        t = applySpread(sqrt(qx * qx + qy * qy), spread);
    } else if (kind == 4u) {
        float qy = dot(q.paint1.xyz, hp);
        float tc = 0.0;
        if (!twoPointConical(vec2(qx, qy), q.extra, q.paint1.w, tc)) return vec4(0.0);
        t = applySpread(tc, spread);
    } else {
        float qy = dot(q.paint1.xyz, hp);
        const float twoPi = 6.28318530718;
        // 同上：mod 把任意角度回绕到 [0, 2π)，取代 GLSL ES 3.00 不提供的 fmod。
        float a = mod(atan(qy, qx) - q.paint1.w, twoPi);
        t = applySpread((a / twoPi - q.extra.x) * q.extra.y, spread);   // 转数 → t（Extra.xy，见 QuadPaint.Conic）
    }
    int row = int(q.paint0.w);
    float f = t * 255.0;
    int k = int(f);
    if (k >= 255) return texelFetch(lut, ivec2(255, row), 0);
    if (k < 0) return texelFetch(lut, ivec2(0, row), 0);
    vec4 c0 = texelFetch(lut, ivec2(k, row), 0);
    vec4 c1 = texelFetch(lut, ivec2(k + 1, row), 0);
    return c0 + (c1 - c0) * (f - float(k));
}

#endif

#if AWAUI_SIMPLE != 1
// 位图采样（QuadPaint.Image，与软件后端 ImageShader 相同）：(u, v) = (paint0·(p,1), paint1·(p,1)) 为纹素坐标；
// extra = 纹素下标的钳制范围 (x0, y0, x1, y1)（含两端）；mode 0 = 最近，1 = 双线性；paint1.w = 不透明度。
// 下标先在浮点域钳制再转整数（巨大或越界的坐标也只会读到钳制范围内的纹素）。
vec4 imageColor(QuadInstance q, vec2 p, uint mode, sampler2D img)
{
    vec3 hp = vec3(p, 1.0);
    vec2 uv = vec2(dot(q.paint0.xyz, hp), dot(q.paint1.xyz, hp));
    vec2 lo = q.extra.xy, hi = q.extra.zw;
    vec4 c;
    if (mode == 0u) {
        c = texelFetch(img, ivec2(clamp(floor(uv), lo, hi)), 0);
    } else {
        vec2 f = uv - 0.5;
        vec2 i0 = floor(f);
        vec2 t = clamp(f - i0, 0.0, 1.0);
        ivec2 a = ivec2(clamp(i0, lo, hi));
        ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
        vec4 c00 = texelFetch(img, ivec2(a.x, a.y), 0);
        vec4 c10 = texelFetch(img, ivec2(b.x, a.y), 0);
        vec4 c01 = texelFetch(img, ivec2(a.x, b.y), 0);
        vec4 c11 = texelFetch(img, ivec2(b.x, b.y), 0);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        c = top + (bottom - top) * t.y;
    }
    if ((q.kinds.y & 512u) != 0u) c.rgb *= c.a;
    return c * q.paint1.w;
}

#endif

#if AWAUI_BLEND
// ---------------------------------------------------------------- 混合（W3C Compositing 1）

float hardLight(float cs, float cb) { return cs <= 0.5 ? cb * 2.0 * cs : cb + (2.0 * cs - 1.0) - cb * (2.0 * cs - 1.0); }

float softLight(float cs, float cb)
{
    if (cs <= 0.5) return cb - (1.0 - 2.0 * cs) * cb * (1.0 - cb);
    float d = cb <= 0.25 ? ((16.0 * cb - 12.0) * cb + 4.0) * cb : sqrt(cb);
    return cb + (2.0 * cs - 1.0) * (d - cb);
}


float luminosity(vec3 c) { return 0.3 * c.x + 0.59 * c.y + 0.11 * c.z; }
float saturation(vec3 c) { return max(c.x, max(c.y, c.z)) - min(c.x, min(c.y, c.z)); }

vec3 clipColor(vec3 c)
{
    float l = luminosity(c);
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (n < 0.0) c = vec3(l) + (c - vec3(l)) * (l / (l - n));
    if (x > 1.0) c = vec3(l) + (c - vec3(l)) * ((1.0 - l) / (x - l));
    return c;
}

vec3 setLuminosity(vec3 c, float l)
{
    return clipColor(c + vec3(l - luminosity(c)));
}

vec3 setSaturation(vec3 c, float s)
{
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (!(x > n)) return vec3(0.0);
    float k = s / (x - n);
    return vec3(c.x == n ? 0.0 : (c.x == x ? s : (c.x - n) * k),
                c.y == n ? 0.0 : (c.y == x ? s : (c.y - n) * k),
                c.z == n ? 0.0 : (c.z == x ? s : (c.z - n) * k));
}

vec3 nonSeparable(vec3 cs, vec3 cb, uint mode)
{
    if (mode == 17u) return setLuminosity(setSaturation(cs, saturation(cb)), luminosity(cb));   // Hue
    if (mode == 18u) return setLuminosity(setSaturation(cb, saturation(cs)), luminosity(cb));   // Saturation
    if (mode == 19u) return setLuminosity(cs, luminosity(cb));                                  // Color
    return setLuminosity(cb, luminosity(cs));                                                   // Luminosity
}

float blendChannel(float cs, float cb, float sa, float da, uint mode)
{
    float Cs = sa > 0.0 ? cs / sa : 0.0;
    float Cb = da > 0.0 ? cb / da : 0.0;
    float b;
    switch (mode) {
        case 6u: b = Cs * Cb; break;                                     // Multiply
        case 7u: b = Cs + Cb - Cs * Cb; break;                           // Screen
        case 8u: b = hardLight(Cb, Cs); break;                           // Overlay
        case 9u: b = min(Cs, Cb); break;                                 // Darken
        case 10u: b = max(Cs, Cb); break;                                // Lighten
        case 11u: b = Cb <= 0.0 ? 0.0 : (Cs >= 1.0 ? 1.0 : min(1.0, Cb / (1.0 - Cs))); break;          // ColorDodge
        case 12u: b = Cb >= 1.0 ? 1.0 : (Cs <= 0.0 ? 0.0 : 1.0 - min(1.0, (1.0 - Cb) / Cs)); break;    // ColorBurn
        case 13u: b = hardLight(Cs, Cb); break;                          // HardLight
        case 14u: b = softLight(Cs, Cb); break;                          // SoftLight
        case 15u: b = abs(Cs - Cb); break;                               // Difference
        case 16u: b = Cs + Cb - 2.0 * Cs * Cb; break;                    // Exclusion
        default: b = Cs; break;
    }
    return cs * (1.0 - da) + cb * (1.0 - sa) + sa * da * b;
}

vec4 blendModes(vec4 s, vec4 d, uint mode)
{
    switch (mode) {
        case 0u: return s + d * (1.0 - s.w);           // SrcOver
        case 1u: return s;                              // Src
        case 2u: return vec4(0.0);                      // Clear
        case 3u: return d * s.w;                        // DstIn
        case 4u: return d * (1.0 - s.w);                // DstOut
        case 5u: return min(vec4(1.0), s + d);          // Plus
        case 21u: return s * d.w;                       // SrcIn
        case 22u: return s * (1.0 - d.w);               // SrcOut
        case 23u: return s * d.w + d * (1.0 - s.w);     // SrcAtop
        case 24u: return d + s * (1.0 - d.w);           // DstOver
        case 25u: return d * s.w + s * (1.0 - d.w);     // DstAtop
        case 26u: return s * (1.0 - d.w) + d * (1.0 - s.w); // Xor
        default: break;
    }
    float sa = s.w, da = d.w;
    if (mode >= 17u && mode <= 20u) {
        vec3 Cs = vec3(sa > 0.0 ? s.x / sa : 0.0, sa > 0.0 ? s.y / sa : 0.0, sa > 0.0 ? s.z / sa : 0.0);
        vec3 Cb = vec3(da > 0.0 ? d.x / da : 0.0, da > 0.0 ? d.y / da : 0.0, da > 0.0 ? d.z / da : 0.0);
        vec3 b = nonSeparable(Cs, Cb, mode);
        return vec4(s.xyz * (1.0 - da) + d.xyz * (1.0 - sa) + (sa * da) * b,
                    sa + da - sa * da);
    }
    return vec4(blendChannel(s.x, d.x, sa, da, mode),
                blendChannel(s.y, d.y, sa, da, mode),
                blendChannel(s.z, d.z, sa, da, mode),
                sa + da - sa * da);
}

#endif

#if AWAUI_SIMPLE == 0 || AWAUI_SIMPLE == 4
// ---------------------------------------------------------------- 滤镜（QuadShape.Filter，与软件后端的 FilterExecutor 逐步相同）

vec4 filterRead(sampler2D t, ivec2 c, vec4 valid)
{
    if (c.x < int(valid.x) || c.y < int(valid.y) || c.x >= int(valid.z) || c.y >= int(valid.w)) return vec4(0.0);
    return texelFetch(t, c, 0);
}

// ---------------------------------------------------------------- 液态玻璃（QuadFilterOp.Glass = 8，与 GlassMath / FilterExecutor.Glass 逐句相同）

float glassPick(vec4 v, int i) {
    return i == 0 ? v.x : (i == 1 ? v.y : (i == 2 ? v.z : v.w));
}

void glassSdf(QuadInstance q, vec2 u, out float s, out vec2 n) {
    float cx = q.shape.x;
    float cy = q.shape.y;
    float hx = q.shape.z;
    float hy = q.shape.w;
    float wx = u.x - cx;
    float wy = u.y - cy;
    float ax = abs(wx);
    float ay = abs(wy);
    int corner = wy < 0.0 ? (wx < 0.0 ? 0 : 1) : (wx < 0.0 ? 3 : 2);
    float rx = glassPick(q.radiiX, corner);
    float ry = glassPick(q.color, corner);
    float ex = ax - (hx - rx);
    float ey = ay - (hy - ry);
    float d;
    float nax;
    float nay;
    if (ex > 0.0 && ey > 0.0 && rx > 0.0 && ry > 0.0) {
        float kx = ex / rx;
        float ky = ey / ry;
        float k = sqrt(kx * kx + ky * ky);
        float gx = ex / (rx * rx);
        float gy = ey / (ry * ry);
        float gl = sqrt(gx * gx + gy * gy);
        d = (k - 1.0) * k / gl;
        nax = gx / gl;
        nay = gy / gl;
    } else {
        float qx = ax - hx;
        float qy = ay - hy;
        if (qx > qy) { d = qx; nax = 1.0; nay = 0.0; }
        else { d = qy; nax = 0.0; nay = 1.0; }
    }
    n = vec2(wx < 0.0 ? -nax : nax, wy < 0.0 ? -nay : nay);
    s = -d;
}

float glassLens(float x) {
    float a = 1.0 - x;
    float a2 = a * a;
    float a4 = a2 * a2;
    float a6 = a4 * a2;
    float b = 1.0 - a4;
    float b15 = b * sqrt(b);
    float den = b15 + a6;
    if (!(den > 0.0)) return 0.0;
    float sinA = sqrt(a6 / den);
    float cosA = sqrt(b15 / den);
    float sinB = sinA * (1.0 / 1.5);
    float cosB = sqrt(1.0 - sinB * sinB);
    float sinD = sinA * cosB - cosA * sinB;
    float cosD = cosA * cosB + sinA * sinB;
    return sinD / cosD * 0.894427191;
}

vec4 glassFetch(sampler2D t, ivec2 c, ivec2 vmin, ivec2 vmax) {
    if (c.x < vmin.x || c.y < vmin.y || c.x >= vmax.x || c.y >= vmax.y) return vec4(0.0);
    return texelFetch(t, c, 0);
}

vec4 glassBilinear(sampler2D t, vec2 uv, ivec2 vmin, ivec2 vmax) {
    if (vmax.x <= vmin.x || vmax.y <= vmin.y) return vec4(0.0);
    uv = clamp(uv, vec2(vmin), vec2(vmax - ivec2(1)));
    vec2 f = floor(uv);
    ivec2 i0 = ivec2(f);
    vec2 tt = uv - f;
    ivec2 i1 = min(i0 + ivec2(1), vmax - ivec2(1));
    vec4 c00 = texelFetch(t, i0, 0);
    vec4 c10 = texelFetch(t, ivec2(i1.x, i0.y), 0);
    vec4 c01 = texelFetch(t, ivec2(i0.x, i1.y), 0);
    vec4 c11 = texelFetch(t, i1, 0);
    vec4 top = c00 + (c10 - c00) * tt.x;
    vec4 bottom = c01 + (c11 - c01) * tt.x;
    return top + (bottom - top) * tt.y;
}

vec4 glassPass(QuadInstance q, ivec2 ip, sampler2D src) {
    ivec2 off = ivec2(q.tex.xy);
    ivec2 vmin = max(ivec2(q.radiiY.xy), ivec2(0));
    ivec2 vmax = min(ivec2(q.radiiY.zw), textureSize(src, 0));
    float i11 = q.paint0.x;
    float i12 = q.paint0.y;
    float i21 = q.paint0.z;
    float i22 = q.paint0.w;
    vec2 pc = vec2(ip) + 0.5;
    float ux = pc.x * i11 + pc.y * i21 + q.paint1.x;
    float uy = pc.x * i12 + pc.y * i22 + q.paint1.y;
    float s;
    vec2 n;
    glassSdf(q, vec2(ux, uy), s, n);
    if (s < 0.0) return glassFetch(src, ip + off, vmin, vmax);
    vec4 c;
    float bezel = q.paint1.z;
    float disp = q.paint1.w;
    float k = q.extra.x;
    // 弧面带 / 高光带之外（平坦区）透镜剖面与高光衰减都为 0，结果恰为原纹素：跳过透镜与位移采样
    bool inBezel = bezel > 0.0 && disp != 0.0 && s < bezel;
    bool inBand = q.extra.y > 0.0 && q.extra.z > 0.0 && s < q.extra.z;
    if (!inBezel && !inBand) return glassFetch(src, ip + off, vmin, vmax);
    if (inBezel) {
        float m = disp * glassLens(min(s / bezel, 1.0));
        float dlx = n.x * m;
        float dly = n.y * m;
        vec2 dd = vec2(dlx * q.clip.x + dly * q.clip.z, dlx * q.clip.y + dly * q.clip.w);
        vec2 b = vec2(ip + off);
        vec4 cg = glassBilinear(src, b + dd, vmin, vmax);
        if (k > 0.0) {
            vec4 cr = glassBilinear(src, b + dd * (1.0 - k), vmin, vmax);
            vec4 cb = glassBilinear(src, b + dd * (1.0 + k), vmin, vmax);
            c = vec4(cr.x, cg.y, cb.z, max(max(cr.w, cg.w), cb.w));
        } else {
            c = cg;
        }
    } else {
        c = glassFetch(src, ip + off, vmin, vmax);
    }
    if (inBand) {
        float t = 1.0 - min(s / q.extra.z, 1.0);
        float band = t * t;
        float dt = n.x * q.tex.z + n.y * q.tex.w;
        float lit = dt > 0.0 ? 0.2 + 0.8 * dt * dt : 0.2 + 0.4 * dt * dt;
        float h = min(q.extra.y * band * lit, 1.0);
        c = vec4(c.xyz + (vec3(c.w) - c.xyz) * h, c.w);
    }
    return c;
}


vec4 filterPass(QuadInstance q, vec2 p, ivec2 ip, sampler2D src, sampler2D src2)
{
    uint op = q.kinds.z;
    ivec2 off = ivec2(q.tex.xy);
    if (op == 8u) return glassPass(q, ip, src);
    if (op == 0u) {
        vec4 c = filterRead(src, ip + off, q.radiiY);
        float a = c.w;
        vec4 u = a > 0.0 ? vec4(c.xyz / a, a) : vec4(0.0, 0.0, 0.0, a);
        float nr = clamp(dot(q.paint0, u) + q.extra.x, 0.0, 1.0);
        float ng = clamp(dot(q.paint1, u) + q.extra.y, 0.0, 1.0);
        float nb = clamp(dot(q.shape, u) + q.extra.z, 0.0, 1.0);
        float na = clamp(dot(q.radiiX, u) + q.extra.w, 0.0, 1.0);
        return vec4(nr * na, ng * na, nb * na, na);
    }
    if (op == 1u) {
        int k = int(q.extra.x);
        vec4 acc = vec4(0.0);
        for (int b = 0; b < k; b++)
            for (int a = 0; a < k; a++)
                acc += filterRead(src, ip * k + ivec2(a, b) + off, q.radiiY);
        return acc / float(k * k);
    }
    if (op == 2u || op == 3u) {
        float inv = q.extra.x;
        int r = int(q.extra.y);
        ivec2 axis = op == 2u ? ivec2(1, 0) : ivec2(0, 1);
        ivec2 c = ip + off;
        vec4 acc = vec4(0.0);
        for (int t = r; t >= 1; t--) {
            float w = exp(-float(t * t) * inv);
            acc += w * (filterRead(src, c - axis * t, q.radiiY) + filterRead(src, c + axis * t, q.radiiY));
        }
        acc += filterRead(src, c, q.radiiY);
        return acc * q.extra.z;
    }
    if (op == 4u) {
        float k = q.extra.x;
        vec2 uv = p / k - 0.5;
        vec2 f = floor(uv);
        vec2 t = uv - f;
        ivec2 i0 = ivec2(f) + off;
        vec4 c00 = filterRead(src, i0, q.radiiY);
        vec4 c10 = filterRead(src, i0 + ivec2(1, 0), q.radiiY);
        vec4 c01 = filterRead(src, i0 + ivec2(0, 1), q.radiiY);
        vec4 c11 = filterRead(src, i0 + ivec2(1, 1), q.radiiY);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        return top + (bottom - top) * t.y;
    }
    vec4 c = filterRead(src, ip + off, q.radiiY);
    float s = filterRead(src2, ip + ivec2(q.paint0.xy), q.radiiX).w;
    return c + q.color * (s * (1.0 - c.w));
}

#endif
// ---------------------------------------------------------------- 片元

void main()
{
    QuadInstance q;
    q.bounds = vec4(0.0);
    q.shape = v_shape;
    q.radiiX = v_radiiX;
    q.radiiY = v_radiiY;
    q.color = v_color;
    q.paint0 = v_paint0;
    q.paint1 = v_paint1;
    q.tex = v_tex;
    q.clip = v_clip;
    q.extra = v_extra;
    q.kinds = v_kinds;

    // 纹理附件：gl_FragCoord 的行号就是左上原点行号；默认帧缓冲需要翻转（canvas 自下而上合成）。
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));
#if AWAUI_SIMPLE == 4
    fragColor = filterPass(q, p, ip, u_coverage, u_lut);
#else
    uint shape = q.kinds.x;
    uint paintBits = q.kinds.y;
    float cov = 1.0;
    vec4 src;

#if !AWAUI_SIMPLE
    if (shape == 7u) {
        fragColor = filterPass(q, p, ip, u_coverage, u_lut);
        return;
    }
#endif
#if AWAUI_SIMPLE == 5
    src = texelFetch(u_coverage, ip + ivec2(q.tex.xy), 0);
    cov = q.color.x;
#else
    if (shape == 4u) {
        src = texelFetch(u_layer, ip + ivec2(q.tex.xy), 0);
        cov = q.color.x;
    } else {
        switch (shape) {
            case 0u: cov = rectCoverage(q.shape, p); break;
            case 1u:
            case 2u: {
                float outer = roundRectCoverage(q.shape, q.radiiX, q.radiiY, p);
                if (shape == 2u) {
                    float lw = q.tex.x - q.shape.x, lh = q.tex.y - q.shape.y;
                    vec4 irx = max(q.radiiX - lw, 0.0), iry = max(q.radiiY - lh, 0.0);
                    float inner = (q.tex.z > q.tex.x && q.tex.w > q.tex.y) ? roundRectCoverage(q.tex, irx, iry, p) : 0.0;
                    outer = clamp(outer - inner, 0.0, 1.0);
                }
                cov = applyAliasing(outer, paintBits);
                break;
            }
            case 3u: cov = texelFetch(u_coverage, ip + ivec2(q.tex.xy), 0).r; break;
            default: {
                // 内、外阴影共用一次模糊调用，减少驱动展开的代码。完全遮挡时跳过。
                bool outside = shape == 5u;
                float box = roundRectCoverage(q.paint0, q.paint1, q.tex, p);
                if (outside ? box >= 1.0 : box <= 0.0) cov = 0.0;
                else {
                    float shadow = shadowShape(q, p);
                    cov = outside ? shadow * (1.0 - box) : (1.0 - shadow) * box;
                }
                break;
            }
        }
        src = q.color;
#if AWAUI_SIMPLE != 1
        uint paint = paintBits & 15u;
        if (paint == 5u) src = imageColor(q, p, (paintBits >> 4) & 15u, u_lut);
#if AWAUI_PAINT
        else if (paint != 0u) src = gradientColor(q, p, paint, (paintBits >> 4) & 15u, u_lut);
#endif
#endif
    }
#endif
    if (q.clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(q.clip.xy), 0).r;
    if (q.clip.w != 0.0) {
        int idx = int(q.clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

#if AWAUI_SIMPLE == 5
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    fragColor = d + (src - d) * cov;
#elif !AWAUI_BLEND
    fragColor = src * cov;
#else
    uint blend = q.kinds.w;
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
#endif
#endif
}`,!!r,!!i,!!o,`#version 300 es
precision highp float;
precision highp int;

// GpuPerspectiveQuadInstance（128 字节）的字段，按 16 字节步长作为实例属性（每实例 8 个 vec4）
layout(location = 0) in vec4 a_v0;
layout(location = 1) in vec4 a_v1;
layout(location = 2) in vec4 a_v2;
layout(location = 3) in vec4 a_v3;
layout(location = 4) in vec4 a_vCoord;
layout(location = 5) in vec4 a_texClamp;
layout(location = 6) in vec4 a_clip;
layout(location = 7) in vec4 a_params;

uniform vec4 u_target;
uniform float u_flipY;

out vec2 v_uv;
out vec2 v_edge;
flat out vec4 v_texClamp;
flat out vec4 v_clip;
flat out vec4 v_params;

void main()
{
    int vid = gl_VertexID & 3;
    vec4 v;
    float vv;
    vec2 edge;
    if (vid == 0) {
        v = a_v0;
        vv = a_vCoord.x;
        edge = vec2(0.0, 0.0);
    } else if (vid == 1) {
        v = a_v1;
        vv = a_vCoord.y;
        edge = vec2(1.0, 0.0);
    } else if (vid == 2) {
        v = a_v2;
        vv = a_vCoord.z;
        edge = vec2(0.0, 1.0);
    } else {
        v = a_v3;
        vv = a_vCoord.w;
        edge = vec2(1.0, 1.0);
    }
    float w = max(v.w, 1e-6);
    float clipX = (v.x - u_target.x * w) * u_target.z - w;
    float clipY = (v.y - u_target.y * w) * u_target.w - w;
    if (u_flipY != 0.0) clipY = -clipY;
    gl_Position = vec4(clipX, clipY, 0.0, w);
    v_uv = vec2(v.z, vv);
    v_edge = edge;
    v_texClamp = a_texClamp;
    v_clip = a_clip;
    v_params = a_params;
}`,`#version 300 es
precision highp float;
precision highp int;

uniform vec4 u_target;
uniform vec4 u_dst;
uniform vec2 u_targetSize;
uniform float u_flipY;
uniform highp sampler2D u_coverage;  // 槽位 0
uniform highp sampler2D u_clip;      // 槽位 2
uniform highp sampler2D u_dstTex;    // 槽位 3
uniform highp sampler2D u_clips;     // 槽位 4：GpuClipShape 数组（4 × N 的 RGBA32F）

in vec2 v_uv;
in vec2 v_edge;
flat in vec4 v_texClamp;
flat in vec4 v_clip;
flat in vec4 v_params;

out vec4 fragColor;

float rectCoverage(vec4 r, vec2 p)
{
    vec2 lo = max(p - 0.5, r.xy);
    vec2 hi = min(p + 0.5, r.zw);
    vec2 o = max(hi - lo, 0.0);
    return o.x * o.y;
}

float halfPlaneCoverage(vec2 n, float s)
{
    float a = max(abs(n.x), abs(n.y));
    float b = min(abs(n.x), abs(n.y));
    float h = 0.5 * (a + b);
    if (s >= h) return 1.0;
    if (s <= -h) return 0.0;
    float k = 0.5 * (a - b);
    if (abs(s) <= k || b < 1e-6) return clamp(0.5 + s / max(a, 1e-6), 0.0, 1.0);
    float t = h - abs(s);
    float corner = t * t / (2.0 * a * b);
    return s > 0.0 ? 1.0 - corner : corner;
}

vec2 cornerRadius(vec4 r, vec4 rx, vec4 ry, vec2 p, out bool left, out bool top)
{
    left = p.x < (r.x + r.z) * 0.5;
    top = p.y < (r.y + r.w) * 0.5;
    if (top) return left ? vec2(rx.x, ry.x) : vec2(rx.y, ry.y);
    return left ? vec2(rx.w, ry.w) : vec2(rx.z, ry.z);
}

float roundRectCoverage(vec4 r, vec4 rx, vec4 ry, vec2 p)
{
    float base = rectCoverage(r, p);
    if (base <= 0.0) return 0.0;
    bool left, top;
    vec2 rad = cornerRadius(r, rx, ry, p, left, top);
    if (rad.x <= 0.0 || rad.y <= 0.0) return base;
    vec2 c = vec2(left ? r.x + rad.x : r.z - rad.x, top ? r.y + rad.y : r.w - rad.y);
    vec2 o = p - c;
    o = vec2(left ? -o.x : o.x, top ? -o.y : o.y);
    if (o.x <= 0.0 || o.y <= 0.0) return base;
    vec2 g = o / (rad * rad);
    float k1 = length(o / rad);
    float k2 = length(g);
    if (k2 <= 0.0) return base;
    float dist = k1 * (k1 - 1.0) / k2;
    vec2 n = g / k2;
    return min(base, halfPlaneCoverage(n, -dist));
}

float hardLight(float cs, float cb) { return cs <= 0.5 ? cb * 2.0 * cs : cb + (2.0 * cs - 1.0) - cb * (2.0 * cs - 1.0); }

float softLight(float cs, float cb)
{
    if (cs <= 0.5) return cb - (1.0 - 2.0 * cs) * cb * (1.0 - cb);
    float d = cb <= 0.25 ? ((16.0 * cb - 12.0) * cb + 4.0) * cb : sqrt(cb);
    return cb + (2.0 * cs - 1.0) * (d - cb);
}

float luminosity(vec3 c) { return 0.3 * c.x + 0.59 * c.y + 0.11 * c.z; }
float saturation(vec3 c) { return max(c.x, max(c.y, c.z)) - min(c.x, min(c.y, c.z)); }

vec3 clipColor(vec3 c)
{
    float l = luminosity(c);
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (n < 0.0) c = vec3(l) + (c - vec3(l)) * (l / (l - n));
    if (x > 1.0) c = vec3(l) + (c - vec3(l)) * ((1.0 - l) / (x - l));
    return c;
}

vec3 setLuminosity(vec3 c, float l) { return clipColor(c + vec3(l - luminosity(c))); }

vec3 setSaturation(vec3 c, float s)
{
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (!(x > n)) return vec3(0.0);
    float k = s / (x - n);
    return vec3(c.x == n ? 0.0 : (c.x == x ? s : (c.x - n) * k),
                c.y == n ? 0.0 : (c.y == x ? s : (c.y - n) * k),
                c.z == n ? 0.0 : (c.z == x ? s : (c.z - n) * k));
}

vec3 nonSeparable(vec3 cs, vec3 cb, uint mode)
{
    if (mode == 17u) return setLuminosity(setSaturation(cs, saturation(cb)), luminosity(cb));
    if (mode == 18u) return setLuminosity(setSaturation(cb, saturation(cs)), luminosity(cb));
    if (mode == 19u) return setLuminosity(cs, luminosity(cb));
    return setLuminosity(cb, luminosity(cs));
}

float blendChannel(float cs, float cb, float sa, float da, uint mode)
{
    float Cs = sa > 0.0 ? cs / sa : 0.0;
    float Cb = da > 0.0 ? cb / da : 0.0;
    float b;
    switch (mode) {
        case 6u: b = Cs * Cb; break;
        case 7u: b = Cs + Cb - Cs * Cb; break;
        case 8u: b = hardLight(Cb, Cs); break;
        case 9u: b = min(Cs, Cb); break;
        case 10u: b = max(Cs, Cb); break;
        case 11u: b = Cb <= 0.0 ? 0.0 : (Cs >= 1.0 ? 1.0 : min(1.0, Cb / (1.0 - Cs))); break;
        case 12u: b = Cb >= 1.0 ? 1.0 : (Cs <= 0.0 ? 0.0 : 1.0 - min(1.0, (1.0 - Cb) / Cs)); break;
        case 13u: b = hardLight(Cs, Cb); break;
        case 14u: b = softLight(Cs, Cb); break;
        case 15u: b = abs(Cs - Cb); break;
        case 16u: b = Cs + Cb - 2.0 * Cs * Cb; break;
        default: b = Cs; break;
    }
    return cs * (1.0 - da) + cb * (1.0 - sa) + sa * da * b;
}

vec4 blendModes(vec4 s, vec4 d, uint mode)
{
    switch (mode) {
        case 0u: return s + d * (1.0 - s.w);
        case 1u: return s;
        case 2u: return vec4(0.0);
        case 3u: return d * s.w;
        case 4u: return d * (1.0 - s.w);
        case 5u: return min(vec4(1.0), s + d);
        case 21u: return s * d.w;
        case 22u: return s * (1.0 - d.w);
        case 23u: return s * d.w + d * (1.0 - s.w);
        case 24u: return d + s * (1.0 - d.w);
        case 25u: return d * s.w + s * (1.0 - d.w);
        case 26u: return s * (1.0 - d.w) + d * (1.0 - s.w);
        default: break;
    }
    float sa = s.w, da = d.w;
    if (mode >= 17u && mode <= 20u) {
        vec3 Cs = vec3(sa > 0.0 ? s.x / sa : 0.0, sa > 0.0 ? s.y / sa : 0.0, sa > 0.0 ? s.z / sa : 0.0);
        vec3 Cb = vec3(da > 0.0 ? d.x / da : 0.0, da > 0.0 ? d.y / da : 0.0, da > 0.0 ? d.z / da : 0.0);
        vec3 b = nonSeparable(Cs, Cb, mode);
        return vec4(s.xyz * (1.0 - da) + d.xyz * (1.0 - sa) + (sa * da) * b, sa + da - sa * da);
    }
    return vec4(blendChannel(s.x, d.x, sa, da, mode),
                blendChannel(s.y, d.y, sa, da, mode),
                blendChannel(s.z, d.z, sa, da, mode),
                sa + da - sa * da);
}

void main()
{
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));

    vec2 lo = v_texClamp.xy, hi = v_texClamp.zw;
    uint flags = uint(v_params.z + 0.5);
    vec4 src;
    if ((flags & 1u) == 0u) {
        src = texelFetch(u_coverage, ivec2(clamp(floor(v_uv), lo, hi)), 0);
    } else {
        vec2 f = v_uv - 0.5;
        vec2 i0 = floor(f);
        vec2 t = clamp(f - i0, 0.0, 1.0);
        ivec2 a = ivec2(clamp(i0, lo, hi));
        ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
        vec4 c00 = texelFetch(u_coverage, ivec2(a.x, a.y), 0);
        vec4 c10 = texelFetch(u_coverage, ivec2(b.x, a.y), 0);
        vec4 c01 = texelFetch(u_coverage, ivec2(a.x, b.y), 0);
        vec4 c11 = texelFetch(u_coverage, ivec2(b.x, b.y), 0);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        src = top + (bottom - top) * t.y;
    }
    if ((flags & 2u) != 0u) {
        src.rgb *= src.a;
    }

    float cov = v_params.x;
    if (v_params.w != 0.0) {
        vec2 edgeDist = min(v_edge, vec2(1.0) - v_edge);
        vec2 fw = max(fwidth(v_edge), vec2(1e-6));
        vec2 ea = clamp(edgeDist / fw + 0.5, 0.0, 1.0);
        cov *= ea.x * ea.y;
    }

    if (v_clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(v_clip.xy), 0).r;
    if (v_clip.w != 0.0) {
        int idx = int(v_clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

    uint blend = uint(v_params.y + 0.5);
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
}`))return a.ReleaseWithoutContext(),null;let f=Me.tJt(),u=(Xi(e,`#version 300 es
precision highp float;
precision highp int;

// GpuTriangleInstance（144 字节）的字段，按 16 字节步长作为实例属性（每实例 9 个 vec4，#324）
layout(location = 0) in vec4 a_v0;
layout(location = 1) in vec4 a_v1;
layout(location = 2) in vec4 a_v2;
layout(location = 3) in vec4 a_c0;
layout(location = 4) in vec4 a_c1;
layout(location = 5) in vec4 a_c2;
layout(location = 6) in vec4 a_texClamp;
layout(location = 7) in vec4 a_clip;
layout(location = 8) in vec4 a_params;

uniform vec4 u_target;
uniform float u_flipY;

out vec4 v_color;
out vec2 v_uv;
flat out vec4 v_texClamp;
flat out vec4 v_clip;
flat out vec4 v_params;

void main()
{
    int vid = gl_VertexID;
    vec4 v;
    vec4 c;
    if (vid == 0) { v = a_v0; c = a_c0; }
    else if (vid == 1) { v = a_v1; c = a_c1; }
    else { v = a_v2; c = a_c2; }
    float clipX = (v.x - u_target.x) * u_target.z - 1.0;
    float clipY = (v.y - u_target.y) * u_target.w - 1.0;
    if (u_flipY != 0.0) clipY = -clipY;
    gl_Position = vec4(clipX, clipY, 0.0, 1.0);
    v_color = c;
    v_uv = v.zw;
    v_texClamp = a_texClamp;
    v_clip = a_clip;
    v_params = a_params;
}`,f)|0)!==0?1:0,m=Ki(e),p=new Wt((m|0)<=0?4096:m,0,0,0,0,1,0,0);return p.tut(u),a.oHe=p,a}finally{C(l)}}catch(c){if(R(l,c)===0)return a.ReleaseWithoutContext(),null;throw c}}})(),"System.Threading.Tasks.Task<[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice>")}nJt(){return"WebGL2"}hS(){return this.oHe}qds(){return this.kye}GetInteropInfo(){this.ThrowIfDisposed();let e=Ue(F($(Uint8Array),1,"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuHandleKind",[7]),null,Ul),n=Ue(F($(Uint8Array),1,"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuSyncKind",[4]),null,Dl),r=this.u0e,i=new Qt,o=h(i);return i=new Qt,new _n(e,n,o,h(i),r)}CreateTexture(e){this.ThrowIfDisposed();let n=s(this.hS()).KY();if((e.get().ge()|0)>(n|0)||(e.get().fe()|0)>(n|0)){let o=`Texture size ${e.get().ge()|0}x${e.get().fe()|0} exceeds the device limit ${n|0}.`;throw I(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],o??"Specified argument was out of the range of valid values.",null,"desc")}let r=this.iut;this.iut=r+1|0;let i=new zt(this,r,e.get().ge(),e.get().fe(),e.get().xi(),e.get().sBe(),1,0,0,0);return q(this.A0e,i,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture"),me(this.rne,i),i}CreateSwapchain(e){if((e??null)===null)throw I(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"surface");if(this.ThrowIfDisposed(),(s(s(e).uds()??(()=>{throw I(["System.NotSupportedException","System.SystemException","System.Exception","System.Object"],"The WebGL device requires a surface that provides IWebCanvasSurface.",null,null)})()).ods()|0)!==(this.u0e|0))throw I(["System.NotSupportedException","System.SystemException","System.Exception","System.Object"],"The surface belongs to a different WebGL canvas.",null,null);return new qn(this,h(s(e).Ht()))}BeginCommands(){this.ThrowIfDisposed();let e=this.Pye;return(e??null)!==null?(this.Pye=null,s(e).Reset()):e=new xt,new Mn(this,e)}ReturnEncoder(e){this.er||(s(e).Reset(),(this.Pye??null)===null&&(this.Pye=e))}WaitIdle(){}AllocateBufferId(){let e=this.rut;return this.rut=e+1|0,e}ReleaseTexture(e){if(jo(this.A0e,e,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture")&&s(e).dte()&&(this._ye|0)>0){let n=this._ye;this._ye=n-1|0}me(this.one,s(e).He())}Submit(e,n,r,i){let o,a;if(this.er)return new Ze("The WebGL device has been disposed.");if(!this.AHe)return new Ze("The WebGL module is not loaded.");if(this.kye)return new Ze(null);if(!Ie(this.rne)&&!Ie(this.one)&&!this._ye&&!this.aBe)o=e,a=n;else{this.BuildPrologue(),this.BuildEpilogue();let l=s(this.iHe).lut(),c=s(this.rHe).lut();if(!l&&!c)o=e,a=n;else{if(a=l+n+c|0,s(this.Lye).length<(a|0)){let f=V.Ct(1024,s(this.Lye).length);for(;(f|0)<(a|0);)f=f*2|0;let u=F($(Uint8Array),f,"System.Byte",null);this.Lye=u}o=this.Lye,(l|0)>0&&Sr(s(this.iHe).sut(),0,o,0,l),(n|0)>0&&Sr(e,0,o,l,n),(c|0)>0&&Sr(s(this.rHe).sut(),0,o,l+n|0,c)}}switch(za(this.u0e,o,a,r,i)|0){case 0:return new Ze(null);case 1:return this.MarkLost(),new Ze("The WebGL context was lost.");default:return new Ze("The WebGL command interpreter failed.")}}BuildPrologue(){let e=this.iHe;s(e).Reset();for(let r=0;r<(Ie(this.rne)|0);r++){let i=At(this.rne,r);if(!s(i).HXt()){let o=s(i).He(),a=i.ge(),l=i.fe(),c=i.xi(),f=i.sBe();s(e).CreateTexture(o,a,l,c,f),i.lBe(1)}}if(Ye(this.rne),(this._ye|0)<=0&&!this.aBe)return;this.aBe=!1;let n=le(this.A0e);{let r=null;try{for(;ue(n);){let i=ce(n);if(!s(i).Tg()){if(s(i).dte()){let o=s(i).He(),a=i.QXt(),l=i.ge(),c=i.fe(),f=i.xi(),u=i.zds(),m=i.Xds();s(e).ImportExternalTexture(o,a,l,c,f,u,m),i.lBe(1)}else if(!s(i).HXt()){let o=s(i).He(),a=i.ge(),l=i.fe(),c=i.xi(),f=i.sBe();s(e).CreateTexture(o,a,l,c,f),i.lBe(1)}}}}catch(i){throw r=N(i),i}finally{se(n),r!==null&&W(r)}}}BuildEpilogue(){let e=this.rHe;s(e).Reset();for(let n=0;n<(Ie(this.one)|0);n++){let r=At(this.one,n);s(e).DestroyTexture(r)}Ye(this.one)}HandleContextLost(){!s(this).er&&!this.kye&&t.prototype.MarkLost.call(this)}HandleContextRestored(){if(s(this).er)return;s(this).kye=!1;let e=le(s(this).A0e);{let n=null;try{for(;ue(e);)s(ce(e)).lBe(0)}catch(r){throw n=N(r),r}finally{se(e),n!==null&&W(n)}}s(this).aBe=!0,(0,this.DeviceRestored)?.()}MarkLost(){if(s(this).kye)return;s(this).kye=!0,Ye(this.rne),Ye(this.one);let e=le(s(this).A0e);{let n=null;try{for(;ue(e);)s(ce(e)).lBe(0)}catch(r){throw n=N(r),r}finally{se(e),n!==null&&W(n)}}s(this).aBe=!0,this.OnDeviceLost()}ReleaseWithoutContext(){this.er=!0,Be.Unregister(this.u0e,this)}ThrowIfDisposed(){if(this.er)throw s(on("WebGLDevice"))}Dispose(){if(this.er)return;this.er=!0,Wo(this.A0e),Ye(this.rne),Ye(this.one),this._ye=0,this.Pye=null;let e=ae("System.Byte[]",Ha);if(this.Lye=e,Be.Unregister(this.u0e,this),!!this.AHe){let n=D(r=>{try{if((()=>{let i=A(r,"System.Exception");return i!==null&&A(i,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{Fa(this.u0e)}finally{C(n)}}catch(r){if(R(n,r)!==0)throw r}}}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},Pr=class t{constructor(){w(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice/<TryCreateAsync>d__17","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Rhi.WebGL.WebGLDevice/<TryCreateAsync>d__17")}Cs=null;$builder=null;Y5=null;Wt=0;alpha=!1;antialias=!1;canvasHandle=0;preserveDrawingBuffer=!1;static ue(e,n){return n??=new t,n.Cs=e.Cs,n.$builder=e.$builder,n.Y5=e.Y5,n.Wt=e.Wt,n.alpha=e.alpha,n.antialias=e.antialias,n.canvasHandle=e.canvasHandle,n.preserveDrawingBuffer=e.preserveDrawingBuffer,n}$fieldsEqual(e){return!(!v(this.Wt,e.Wt,"System.Int32")||!v(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncTaskMethodBuilder<[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice>")||!v(this.canvasHandle,e.canvasHandle,"System.Int32")||!v(this.alpha,e.alpha,"System.Boolean")||!v(this.antialias,e.antialias,"System.Boolean")||!v(this.preserveDrawingBuffer,e.preserveDrawingBuffer,"System.Boolean")||!v(this.Y5,e.Y5,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice")||!v(this.Cs,e.Cs,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter"))}$hashCode(){return K(this.Wt,"System.Int32")}MoveNext(){let e,n,r=this.Wt;{let i=D(o=>1);try{try{t:{e:{if(!r)break e;if((this.canvasHandle|0)>0){this.Y5=new jt(this.canvasHandle,0);break e}e=null;break t}{let o=D(a=>{try{if((()=>{let l=A(a,"System.Exception");return l!==null&&A(l,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{if(r){if(n=J(ie(Vi(),1)),!ee(n)){this.Wt=0,this.Cs=n,we(z(G(this,null,()=>this,u=>{h(u,this)}),"$builder",u=>G(u,"$builder",()=>u.get().$builder,m=>{u.get().$builder=m}),!0),g(()=>n,u=>{n=u}),this,u=>u.MoveNext());return}}else n=this.Cs,this.Cs=null,this.Wt=-1;Z(n),s(this.Y5).AHe=!0;let a=this.canvasHandle,l=this.alpha,c=this.antialias,f=this.preserveDrawingBuffer;if(Yi(a,`#version 300 es
precision highp float;
precision highp int;

// GpuQuadInstance（176 字节）的字段，按 16 字节步长作为实例属性（每实例 11 个四元组）
layout(location = 0) in vec4 a_bounds;
layout(location = 1) in vec4 a_shape;
layout(location = 2) in vec4 a_radiiX;
layout(location = 3) in vec4 a_radiiY;
layout(location = 4) in vec4 a_color;
layout(location = 5) in vec4 a_paint0;
layout(location = 6) in vec4 a_paint1;
layout(location = 7) in vec4 a_tex;
layout(location = 8) in vec4 a_clip;
layout(location = 9) in vec4 a_extra;
layout(location = 10) in uvec4 a_kinds;

uniform vec4 u_target; // xy = 附件左上角设备像素，zw = 2 / 宽、2 / 高
uniform float u_flipY; // 1 = 默认帧缓冲（canvas 显示需要 y 翻转），0 = 纹理（存储行号即左上原点行号）

flat out vec4 v_shape;
flat out vec4 v_radiiX;
flat out vec4 v_radiiY;
flat out vec4 v_color;
flat out vec4 v_paint0;
flat out vec4 v_paint1;
flat out vec4 v_tex;
flat out vec4 v_clip;
flat out vec4 v_extra;
flat out uvec4 v_kinds;

void main()
{
    float x = ((gl_VertexID & 1) != 0) ? a_bounds.z : a_bounds.x;
    float y = ((gl_VertexID & 2) != 0) ? a_bounds.w : a_bounds.y;
    float ndcY = (y - u_target.y) * u_target.w - 1.0;
    if (u_flipY != 0.0) ndcY = -ndcY;
    gl_Position = vec4((x - u_target.x) * u_target.z - 1.0, ndcY, 0.0, 1.0);
    v_shape = a_shape;
    v_radiiX = a_radiiX;
    v_radiiY = a_radiiY;
    v_color = a_color;
    v_paint0 = a_paint0;
    v_paint1 = a_paint1;
    v_tex = a_tex;
    v_clip = a_clip;
    v_extra = a_extra;
    v_kinds = a_kinds;
}`,`#version 300 es
// awaui-webgl.js 按批次选用 0（完整）、1（纯色）、2（含位图）、3（混合）、
// 4（滤镜）、5（Src 图层合成）或 6（渐变、无混合）。
#define AWAUI_SIMPLE 0
#define AWAUI_BLEND (AWAUI_SIMPLE == 0 || AWAUI_SIMPLE == 3)
#define AWAUI_PAINT (AWAUI_BLEND || AWAUI_SIMPLE == 6)
precision highp float;
precision highp int;

struct QuadInstance {
    vec4 bounds;
    vec4 shape;
    vec4 radiiX;
    vec4 radiiY;
    vec4 color;
    vec4 paint0;
    vec4 paint1;
    vec4 tex;
    vec4 clip;
    vec4 extra;
    uvec4 kinds;
};

uniform vec4 u_target;
uniform vec4 u_dst;
uniform vec2 u_targetSize;      // 附件的设备像素尺寸（附件的存储行 0 在左下）
uniform float u_flipY;          // 1 = 默认帧缓冲（gl_FragCoord 是翻转的），0 = 纹理
uniform highp sampler2D u_coverage;  // 槽位 0
#if (AWAUI_SIMPLE >= 1 && AWAUI_SIMPLE <= 3) || AWAUI_SIMPLE == 6
// 蒙版与离屏图层都来自逻辑槽位 0；未读的采样器保留各自的纹理格式。
uniform highp sampler2D u_layer;
#else
#define u_layer u_coverage
#endif
uniform highp sampler2D u_lut;       // 槽位 1
uniform highp sampler2D u_clip;      // 槽位 2
uniform highp sampler2D u_dstTex;    // 槽位 3
uniform highp sampler2D u_clips;     // 槽位 4：GpuClipShape 数组（4 × N 的 RGBA32F）

flat in vec4 v_shape;
flat in vec4 v_radiiX;
flat in vec4 v_radiiY;
flat in vec4 v_color;
flat in vec4 v_paint0;
flat in vec4 v_paint1;
flat in vec4 v_tex;
flat in vec4 v_clip;
flat in vec4 v_extra;
flat in uvec4 v_kinds;

out vec4 fragColor;

// ---------------------------------------------------------------- 覆盖率

// 像素 [p-0.5, p+0.5]² 与矩形 r 的重叠面积（与软件后端 FillRect 相同）
float rectCoverage(vec4 r, vec2 p)
{
    vec2 lo = max(p - 0.5, r.xy);
    vec2 hi = min(p + 0.5, r.zw);
    vec2 o = max(hi - lo, 0.0);
    return o.x * o.y;
}

// 单位像素被半平面 { x : n·(x − c) ≤ s } 覆盖的精确面积；n 为单位向量，s 为像素中心到边界的有符号距离（内部为正）
float halfPlaneCoverage(vec2 n, float s)
{
    float a = max(abs(n.x), abs(n.y));
    float b = min(abs(n.x), abs(n.y));
    float h = 0.5 * (a + b);
    if (s >= h) return 1.0;
    if (s <= -h) return 0.0;
    float k = 0.5 * (a - b);
    if (abs(s) <= k || b < 1e-6) return clamp(0.5 + s / max(a, 1e-6), 0.0, 1.0);
    float t = h - abs(s);
    float corner = t * t / (2.0 * a * b);
    return s > 0.0 ? 1.0 - corner : corner;
}

vec2 cornerRadius(vec4 r, vec4 rx, vec4 ry, vec2 p, out bool left, out bool top)
{
    left = p.x < (r.x + r.z) * 0.5;
    top = p.y < (r.y + r.w) * 0.5;
    if (top) return left ? vec2(rx.x, ry.x) : vec2(rx.y, ry.y);
    return left ? vec2(rx.w, ry.w) : vec2(rx.z, ry.z);
}

float roundRectCoverage(vec4 r, vec4 rx, vec4 ry, vec2 p)
{
    float base = rectCoverage(r, p);
    if (base <= 0.0) return 0.0;
    bool left, top;
    vec2 rad = cornerRadius(r, rx, ry, p, left, top);
    if (rad.x <= 0.0 || rad.y <= 0.0) return base;
    vec2 c = vec2(left ? r.x + rad.x : r.z - rad.x, top ? r.y + rad.y : r.w - rad.y);
    vec2 o = p - c;
    o = vec2(left ? -o.x : o.x, top ? -o.y : o.y);   // 指向角外为正
    if (o.x <= 0.0 || o.y <= 0.0) return base;
    // 到椭圆的近似有符号距离（圆时精确）与法线
    vec2 g = o / (rad * rad);
    float k1 = length(o / rad);
    float k2 = length(g);
    if (k2 <= 0.0) return base;
    float dist = k1 * (k1 - 1.0) / k2;
    vec2 n = g / k2;
    return min(base, halfPlaneCoverage(n, -dist));
}

float applyAliasing(float cov, uint paintBits)
{
    return (paintBits & 256u) != 0u ? (cov >= 0.5 ? 1.0 : 0.0) : cov;
}

// ---------------------------------------------------------------- 阴影（解析高斯模糊）

// Abramowitz–Stegun 7.1.26，最大误差 1.5e-7
float erfApprox(float x)
{
    float a = abs(x);
    float t = 1.0 / (1.0 + 0.3275911 * a);
    float y = 1.0 - (((((1.061405429 * t - 1.453152027) * t) + 1.421413741) * t - 0.284496736) * t + 0.254829592) * t * exp(-a * a);
    return x < 0.0 ? -y : y;
}

// 标准差 sigma 的高斯分布在 (-inf, x] 上的积分
float gaussCdf(float x, float sigma)
{
    return 0.5 + 0.5 * erfApprox(x * (0.70710678 / sigma));
}

// 圆角矩形在高度 y 处的水平范围
vec2 roundRectSpan(vec4 r, vec4 rx, vec4 ry, float y)
{
    float l = r.x, rr = r.z;
    if (rx.x > 0.0 && ry.x > 0.0 && y < r.y + ry.x) {
        float d = (r.y + ry.x - y) / ry.x;
        l = r.x + rx.x * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    } else if (rx.w > 0.0 && ry.w > 0.0 && y > r.w - ry.w) {
        float d = (y - (r.w - ry.w)) / ry.w;
        l = r.x + rx.w * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    }
    if (rx.y > 0.0 && ry.y > 0.0 && y < r.y + ry.y) {
        float d = (r.y + ry.y - y) / ry.y;
        rr = r.z - rx.y * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    } else if (rx.z > 0.0 && ry.z > 0.0 && y > r.w - ry.z) {
        float d = (y - (r.w - ry.z)) / ry.z;
        rr = r.z - rx.z * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    }
    return vec2(l, rr);
}

// [y0, y1] 上按 n 段分段常数积分：∑ 横向覆盖(y_k) · 纵向高斯权重
float blurBand(vec4 r, vec4 rx, vec4 ry, float sigma, vec2 p, float y0, float y1, int n)
{
    if (y1 <= y0) return 0.0;
    float step = (y1 - y0) / float(n);
    float sum = 0.0;
    float prev = gaussCdf(p.y - y0, sigma);
    for (int i = 0; i < n; i++) {
        float ya = y0 + step * float(i);
        float yb = ya + step;
        float next = gaussCdf(p.y - yb, sigma);
        vec2 span = roundRectSpan(r, rx, ry, 0.5 * (ya + yb));
        float h = gaussCdf(p.x - span.x, sigma) - gaussCdf(p.x - span.y, sigma);
        sum += h * (prev - next);
        prev = next;
    }
    return sum;
}

// 圆角矩形覆盖率与各向同性高斯核的卷积：直边部分在 y 方向精确积分，圆角带按分段常数积分
float blurredRoundRect(vec4 r, vec4 rx, vec4 ry, float sigma, vec2 p)
{
    float reach = 4.0 * sigma;
    float y0 = max(r.y, p.y - reach), y1 = min(r.w, p.y + reach);
    if (y1 <= y0) return 0.0;
    // 离左右两侧的圆角列都超过 4σ：横向因子恒为 1，只剩纵向的闭式积分
    if (p.x - reach > r.x + max(rx.x, rx.w) && p.x + reach < r.z - max(rx.y, rx.z))
        return clamp(gaussCdf(p.y - r.y, sigma) - gaussCdf(p.y - r.w, sigma), 0.0, 1.0);
    float m0 = min(r.y + max(ry.x, ry.y), r.w);
    float m1 = max(r.w - max(ry.z, ry.w), m0);
    float sum = 0.0;
    sum += blurBand(r, rx, ry, sigma, p, y0, min(y1, m0), 12);
    float a = max(y0, m0), b = min(y1, m1);
    if (b > a) {
        float h = gaussCdf(p.x - r.x, sigma) - gaussCdf(p.x - r.z, sigma);
        sum += h * (gaussCdf(p.y - a, sigma) - gaussCdf(p.y - b, sigma));
    }
    sum += blurBand(r, rx, ry, sigma, p, max(y0, m1), y1, 12);
    return clamp(sum, 0.0, 1.0);
}

float shadowShape(QuadInstance q, vec2 p)
{
    float sigma = q.extra.x;
    return sigma < 0.3 ? roundRectCoverage(q.shape, q.radiiX, q.radiiY, p)
                       : blurredRoundRect(q.shape, q.radiiX, q.radiiY, sigma, p);
}

#if AWAUI_PAINT
// ---------------------------------------------------------------- 画刷

float applySpread(float t, uint spread)
{
    if (spread == 1u) return t - floor(t);
    if (spread == 2u) {
        // GLSL ES 3.00 没有 fmod（ANGLE 也拒绝它）；mod 正好是 d 上的 [0, d) 回绕，
        // 与 Metal 的 fmod 加负值补偿等价。
        float m = mod(t, 2.0);
        return m > 1.0 ? 2.0 - m : m;
    }
    return clamp(t, 0.0, 1.0);
}

// 双点锥形渐变（QuadPaint.TwoPointConical）：取 r0 + t·dr ≥ 0 的最大根；无解返回 false（像素透明）。
// 不用 NaN 表示无解：着色器按快速数学编译，NaN 的比较与 isnan 不可靠。
bool twoPointConical(vec2 q, vec4 e, float a, out float t)
{
    float b = dot(q, e.xy) + e.z * e.w;
    float c = dot(q, q) - e.z * e.z;
    if (abs(a) < 1e-5) {
        if (b == 0.0) return false;
        t = c / (2.0 * b);
        return e.z + t * e.w >= 0.0;
    }
    float disc = b * b - a * c;
    if (disc < 0.0) return false;
    float sq = sqrt(disc);
    float t1 = (b + sq) / a, t2 = (b - sq) / a;
    float hi = max(t1, t2), lo = min(t1, t2);
    if (e.z + hi * e.w >= 0.0) { t = hi; return true; }
    if (e.z + lo * e.w >= 0.0) { t = lo; return true; }
    return false;
}

vec4 gradientColor(QuadInstance q, vec2 p, uint kind, uint spread, sampler2D lut)
{
    vec3 hp = vec3(p, 1.0);
    float qx = dot(q.paint0.xyz, hp);
    float t;
    if (kind == 1u) {
        t = applySpread(qx, spread);
    } else if (kind == 2u) {
        float qy = dot(q.paint1.xyz, hp);
        t = applySpread(sqrt(qx * qx + qy * qy), spread);
    } else if (kind == 4u) {
        float qy = dot(q.paint1.xyz, hp);
        float tc = 0.0;
        if (!twoPointConical(vec2(qx, qy), q.extra, q.paint1.w, tc)) return vec4(0.0);
        t = applySpread(tc, spread);
    } else {
        float qy = dot(q.paint1.xyz, hp);
        const float twoPi = 6.28318530718;
        // 同上：mod 把任意角度回绕到 [0, 2π)，取代 GLSL ES 3.00 不提供的 fmod。
        float a = mod(atan(qy, qx) - q.paint1.w, twoPi);
        t = applySpread((a / twoPi - q.extra.x) * q.extra.y, spread);   // 转数 → t（Extra.xy，见 QuadPaint.Conic）
    }
    int row = int(q.paint0.w);
    float f = t * 255.0;
    int k = int(f);
    if (k >= 255) return texelFetch(lut, ivec2(255, row), 0);
    if (k < 0) return texelFetch(lut, ivec2(0, row), 0);
    vec4 c0 = texelFetch(lut, ivec2(k, row), 0);
    vec4 c1 = texelFetch(lut, ivec2(k + 1, row), 0);
    return c0 + (c1 - c0) * (f - float(k));
}

#endif

#if AWAUI_SIMPLE != 1
// 位图采样（QuadPaint.Image，与软件后端 ImageShader 相同）：(u, v) = (paint0·(p,1), paint1·(p,1)) 为纹素坐标；
// extra = 纹素下标的钳制范围 (x0, y0, x1, y1)（含两端）；mode 0 = 最近，1 = 双线性；paint1.w = 不透明度。
// 下标先在浮点域钳制再转整数（巨大或越界的坐标也只会读到钳制范围内的纹素）。
vec4 imageColor(QuadInstance q, vec2 p, uint mode, sampler2D img)
{
    vec3 hp = vec3(p, 1.0);
    vec2 uv = vec2(dot(q.paint0.xyz, hp), dot(q.paint1.xyz, hp));
    vec2 lo = q.extra.xy, hi = q.extra.zw;
    vec4 c;
    if (mode == 0u) {
        c = texelFetch(img, ivec2(clamp(floor(uv), lo, hi)), 0);
    } else {
        vec2 f = uv - 0.5;
        vec2 i0 = floor(f);
        vec2 t = clamp(f - i0, 0.0, 1.0);
        ivec2 a = ivec2(clamp(i0, lo, hi));
        ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
        vec4 c00 = texelFetch(img, ivec2(a.x, a.y), 0);
        vec4 c10 = texelFetch(img, ivec2(b.x, a.y), 0);
        vec4 c01 = texelFetch(img, ivec2(a.x, b.y), 0);
        vec4 c11 = texelFetch(img, ivec2(b.x, b.y), 0);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        c = top + (bottom - top) * t.y;
    }
    if ((q.kinds.y & 512u) != 0u) c.rgb *= c.a;
    return c * q.paint1.w;
}

#endif

#if AWAUI_BLEND
// ---------------------------------------------------------------- 混合（W3C Compositing 1）

float hardLight(float cs, float cb) { return cs <= 0.5 ? cb * 2.0 * cs : cb + (2.0 * cs - 1.0) - cb * (2.0 * cs - 1.0); }

float softLight(float cs, float cb)
{
    if (cs <= 0.5) return cb - (1.0 - 2.0 * cs) * cb * (1.0 - cb);
    float d = cb <= 0.25 ? ((16.0 * cb - 12.0) * cb + 4.0) * cb : sqrt(cb);
    return cb + (2.0 * cs - 1.0) * (d - cb);
}


float luminosity(vec3 c) { return 0.3 * c.x + 0.59 * c.y + 0.11 * c.z; }
float saturation(vec3 c) { return max(c.x, max(c.y, c.z)) - min(c.x, min(c.y, c.z)); }

vec3 clipColor(vec3 c)
{
    float l = luminosity(c);
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (n < 0.0) c = vec3(l) + (c - vec3(l)) * (l / (l - n));
    if (x > 1.0) c = vec3(l) + (c - vec3(l)) * ((1.0 - l) / (x - l));
    return c;
}

vec3 setLuminosity(vec3 c, float l)
{
    return clipColor(c + vec3(l - luminosity(c)));
}

vec3 setSaturation(vec3 c, float s)
{
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (!(x > n)) return vec3(0.0);
    float k = s / (x - n);
    return vec3(c.x == n ? 0.0 : (c.x == x ? s : (c.x - n) * k),
                c.y == n ? 0.0 : (c.y == x ? s : (c.y - n) * k),
                c.z == n ? 0.0 : (c.z == x ? s : (c.z - n) * k));
}

vec3 nonSeparable(vec3 cs, vec3 cb, uint mode)
{
    if (mode == 17u) return setLuminosity(setSaturation(cs, saturation(cb)), luminosity(cb));   // Hue
    if (mode == 18u) return setLuminosity(setSaturation(cb, saturation(cs)), luminosity(cb));   // Saturation
    if (mode == 19u) return setLuminosity(cs, luminosity(cb));                                  // Color
    return setLuminosity(cb, luminosity(cs));                                                   // Luminosity
}

float blendChannel(float cs, float cb, float sa, float da, uint mode)
{
    float Cs = sa > 0.0 ? cs / sa : 0.0;
    float Cb = da > 0.0 ? cb / da : 0.0;
    float b;
    switch (mode) {
        case 6u: b = Cs * Cb; break;                                     // Multiply
        case 7u: b = Cs + Cb - Cs * Cb; break;                           // Screen
        case 8u: b = hardLight(Cb, Cs); break;                           // Overlay
        case 9u: b = min(Cs, Cb); break;                                 // Darken
        case 10u: b = max(Cs, Cb); break;                                // Lighten
        case 11u: b = Cb <= 0.0 ? 0.0 : (Cs >= 1.0 ? 1.0 : min(1.0, Cb / (1.0 - Cs))); break;          // ColorDodge
        case 12u: b = Cb >= 1.0 ? 1.0 : (Cs <= 0.0 ? 0.0 : 1.0 - min(1.0, (1.0 - Cb) / Cs)); break;    // ColorBurn
        case 13u: b = hardLight(Cs, Cb); break;                          // HardLight
        case 14u: b = softLight(Cs, Cb); break;                          // SoftLight
        case 15u: b = abs(Cs - Cb); break;                               // Difference
        case 16u: b = Cs + Cb - 2.0 * Cs * Cb; break;                    // Exclusion
        default: b = Cs; break;
    }
    return cs * (1.0 - da) + cb * (1.0 - sa) + sa * da * b;
}

vec4 blendModes(vec4 s, vec4 d, uint mode)
{
    switch (mode) {
        case 0u: return s + d * (1.0 - s.w);           // SrcOver
        case 1u: return s;                              // Src
        case 2u: return vec4(0.0);                      // Clear
        case 3u: return d * s.w;                        // DstIn
        case 4u: return d * (1.0 - s.w);                // DstOut
        case 5u: return min(vec4(1.0), s + d);          // Plus
        case 21u: return s * d.w;                       // SrcIn
        case 22u: return s * (1.0 - d.w);               // SrcOut
        case 23u: return s * d.w + d * (1.0 - s.w);     // SrcAtop
        case 24u: return d + s * (1.0 - d.w);           // DstOver
        case 25u: return d * s.w + s * (1.0 - d.w);     // DstAtop
        case 26u: return s * (1.0 - d.w) + d * (1.0 - s.w); // Xor
        default: break;
    }
    float sa = s.w, da = d.w;
    if (mode >= 17u && mode <= 20u) {
        vec3 Cs = vec3(sa > 0.0 ? s.x / sa : 0.0, sa > 0.0 ? s.y / sa : 0.0, sa > 0.0 ? s.z / sa : 0.0);
        vec3 Cb = vec3(da > 0.0 ? d.x / da : 0.0, da > 0.0 ? d.y / da : 0.0, da > 0.0 ? d.z / da : 0.0);
        vec3 b = nonSeparable(Cs, Cb, mode);
        return vec4(s.xyz * (1.0 - da) + d.xyz * (1.0 - sa) + (sa * da) * b,
                    sa + da - sa * da);
    }
    return vec4(blendChannel(s.x, d.x, sa, da, mode),
                blendChannel(s.y, d.y, sa, da, mode),
                blendChannel(s.z, d.z, sa, da, mode),
                sa + da - sa * da);
}

#endif

#if AWAUI_SIMPLE == 0 || AWAUI_SIMPLE == 4
// ---------------------------------------------------------------- 滤镜（QuadShape.Filter，与软件后端的 FilterExecutor 逐步相同）

vec4 filterRead(sampler2D t, ivec2 c, vec4 valid)
{
    if (c.x < int(valid.x) || c.y < int(valid.y) || c.x >= int(valid.z) || c.y >= int(valid.w)) return vec4(0.0);
    return texelFetch(t, c, 0);
}

// ---------------------------------------------------------------- 液态玻璃（QuadFilterOp.Glass = 8，与 GlassMath / FilterExecutor.Glass 逐句相同）

float glassPick(vec4 v, int i) {
    return i == 0 ? v.x : (i == 1 ? v.y : (i == 2 ? v.z : v.w));
}

void glassSdf(QuadInstance q, vec2 u, out float s, out vec2 n) {
    float cx = q.shape.x;
    float cy = q.shape.y;
    float hx = q.shape.z;
    float hy = q.shape.w;
    float wx = u.x - cx;
    float wy = u.y - cy;
    float ax = abs(wx);
    float ay = abs(wy);
    int corner = wy < 0.0 ? (wx < 0.0 ? 0 : 1) : (wx < 0.0 ? 3 : 2);
    float rx = glassPick(q.radiiX, corner);
    float ry = glassPick(q.color, corner);
    float ex = ax - (hx - rx);
    float ey = ay - (hy - ry);
    float d;
    float nax;
    float nay;
    if (ex > 0.0 && ey > 0.0 && rx > 0.0 && ry > 0.0) {
        float kx = ex / rx;
        float ky = ey / ry;
        float k = sqrt(kx * kx + ky * ky);
        float gx = ex / (rx * rx);
        float gy = ey / (ry * ry);
        float gl = sqrt(gx * gx + gy * gy);
        d = (k - 1.0) * k / gl;
        nax = gx / gl;
        nay = gy / gl;
    } else {
        float qx = ax - hx;
        float qy = ay - hy;
        if (qx > qy) { d = qx; nax = 1.0; nay = 0.0; }
        else { d = qy; nax = 0.0; nay = 1.0; }
    }
    n = vec2(wx < 0.0 ? -nax : nax, wy < 0.0 ? -nay : nay);
    s = -d;
}

float glassLens(float x) {
    float a = 1.0 - x;
    float a2 = a * a;
    float a4 = a2 * a2;
    float a6 = a4 * a2;
    float b = 1.0 - a4;
    float b15 = b * sqrt(b);
    float den = b15 + a6;
    if (!(den > 0.0)) return 0.0;
    float sinA = sqrt(a6 / den);
    float cosA = sqrt(b15 / den);
    float sinB = sinA * (1.0 / 1.5);
    float cosB = sqrt(1.0 - sinB * sinB);
    float sinD = sinA * cosB - cosA * sinB;
    float cosD = cosA * cosB + sinA * sinB;
    return sinD / cosD * 0.894427191;
}

vec4 glassFetch(sampler2D t, ivec2 c, ivec2 vmin, ivec2 vmax) {
    if (c.x < vmin.x || c.y < vmin.y || c.x >= vmax.x || c.y >= vmax.y) return vec4(0.0);
    return texelFetch(t, c, 0);
}

vec4 glassBilinear(sampler2D t, vec2 uv, ivec2 vmin, ivec2 vmax) {
    if (vmax.x <= vmin.x || vmax.y <= vmin.y) return vec4(0.0);
    uv = clamp(uv, vec2(vmin), vec2(vmax - ivec2(1)));
    vec2 f = floor(uv);
    ivec2 i0 = ivec2(f);
    vec2 tt = uv - f;
    ivec2 i1 = min(i0 + ivec2(1), vmax - ivec2(1));
    vec4 c00 = texelFetch(t, i0, 0);
    vec4 c10 = texelFetch(t, ivec2(i1.x, i0.y), 0);
    vec4 c01 = texelFetch(t, ivec2(i0.x, i1.y), 0);
    vec4 c11 = texelFetch(t, i1, 0);
    vec4 top = c00 + (c10 - c00) * tt.x;
    vec4 bottom = c01 + (c11 - c01) * tt.x;
    return top + (bottom - top) * tt.y;
}

vec4 glassPass(QuadInstance q, ivec2 ip, sampler2D src) {
    ivec2 off = ivec2(q.tex.xy);
    ivec2 vmin = max(ivec2(q.radiiY.xy), ivec2(0));
    ivec2 vmax = min(ivec2(q.radiiY.zw), textureSize(src, 0));
    float i11 = q.paint0.x;
    float i12 = q.paint0.y;
    float i21 = q.paint0.z;
    float i22 = q.paint0.w;
    vec2 pc = vec2(ip) + 0.5;
    float ux = pc.x * i11 + pc.y * i21 + q.paint1.x;
    float uy = pc.x * i12 + pc.y * i22 + q.paint1.y;
    float s;
    vec2 n;
    glassSdf(q, vec2(ux, uy), s, n);
    if (s < 0.0) return glassFetch(src, ip + off, vmin, vmax);
    vec4 c;
    float bezel = q.paint1.z;
    float disp = q.paint1.w;
    float k = q.extra.x;
    // 弧面带 / 高光带之外（平坦区）透镜剖面与高光衰减都为 0，结果恰为原纹素：跳过透镜与位移采样
    bool inBezel = bezel > 0.0 && disp != 0.0 && s < bezel;
    bool inBand = q.extra.y > 0.0 && q.extra.z > 0.0 && s < q.extra.z;
    if (!inBezel && !inBand) return glassFetch(src, ip + off, vmin, vmax);
    if (inBezel) {
        float m = disp * glassLens(min(s / bezel, 1.0));
        float dlx = n.x * m;
        float dly = n.y * m;
        vec2 dd = vec2(dlx * q.clip.x + dly * q.clip.z, dlx * q.clip.y + dly * q.clip.w);
        vec2 b = vec2(ip + off);
        vec4 cg = glassBilinear(src, b + dd, vmin, vmax);
        if (k > 0.0) {
            vec4 cr = glassBilinear(src, b + dd * (1.0 - k), vmin, vmax);
            vec4 cb = glassBilinear(src, b + dd * (1.0 + k), vmin, vmax);
            c = vec4(cr.x, cg.y, cb.z, max(max(cr.w, cg.w), cb.w));
        } else {
            c = cg;
        }
    } else {
        c = glassFetch(src, ip + off, vmin, vmax);
    }
    if (inBand) {
        float t = 1.0 - min(s / q.extra.z, 1.0);
        float band = t * t;
        float dt = n.x * q.tex.z + n.y * q.tex.w;
        float lit = dt > 0.0 ? 0.2 + 0.8 * dt * dt : 0.2 + 0.4 * dt * dt;
        float h = min(q.extra.y * band * lit, 1.0);
        c = vec4(c.xyz + (vec3(c.w) - c.xyz) * h, c.w);
    }
    return c;
}


vec4 filterPass(QuadInstance q, vec2 p, ivec2 ip, sampler2D src, sampler2D src2)
{
    uint op = q.kinds.z;
    ivec2 off = ivec2(q.tex.xy);
    if (op == 8u) return glassPass(q, ip, src);
    if (op == 0u) {
        vec4 c = filterRead(src, ip + off, q.radiiY);
        float a = c.w;
        vec4 u = a > 0.0 ? vec4(c.xyz / a, a) : vec4(0.0, 0.0, 0.0, a);
        float nr = clamp(dot(q.paint0, u) + q.extra.x, 0.0, 1.0);
        float ng = clamp(dot(q.paint1, u) + q.extra.y, 0.0, 1.0);
        float nb = clamp(dot(q.shape, u) + q.extra.z, 0.0, 1.0);
        float na = clamp(dot(q.radiiX, u) + q.extra.w, 0.0, 1.0);
        return vec4(nr * na, ng * na, nb * na, na);
    }
    if (op == 1u) {
        int k = int(q.extra.x);
        vec4 acc = vec4(0.0);
        for (int b = 0; b < k; b++)
            for (int a = 0; a < k; a++)
                acc += filterRead(src, ip * k + ivec2(a, b) + off, q.radiiY);
        return acc / float(k * k);
    }
    if (op == 2u || op == 3u) {
        float inv = q.extra.x;
        int r = int(q.extra.y);
        ivec2 axis = op == 2u ? ivec2(1, 0) : ivec2(0, 1);
        ivec2 c = ip + off;
        vec4 acc = vec4(0.0);
        for (int t = r; t >= 1; t--) {
            float w = exp(-float(t * t) * inv);
            acc += w * (filterRead(src, c - axis * t, q.radiiY) + filterRead(src, c + axis * t, q.radiiY));
        }
        acc += filterRead(src, c, q.radiiY);
        return acc * q.extra.z;
    }
    if (op == 4u) {
        float k = q.extra.x;
        vec2 uv = p / k - 0.5;
        vec2 f = floor(uv);
        vec2 t = uv - f;
        ivec2 i0 = ivec2(f) + off;
        vec4 c00 = filterRead(src, i0, q.radiiY);
        vec4 c10 = filterRead(src, i0 + ivec2(1, 0), q.radiiY);
        vec4 c01 = filterRead(src, i0 + ivec2(0, 1), q.radiiY);
        vec4 c11 = filterRead(src, i0 + ivec2(1, 1), q.radiiY);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        return top + (bottom - top) * t.y;
    }
    vec4 c = filterRead(src, ip + off, q.radiiY);
    float s = filterRead(src2, ip + ivec2(q.paint0.xy), q.radiiX).w;
    return c + q.color * (s * (1.0 - c.w));
}

#endif
// ---------------------------------------------------------------- 片元

void main()
{
    QuadInstance q;
    q.bounds = vec4(0.0);
    q.shape = v_shape;
    q.radiiX = v_radiiX;
    q.radiiY = v_radiiY;
    q.color = v_color;
    q.paint0 = v_paint0;
    q.paint1 = v_paint1;
    q.tex = v_tex;
    q.clip = v_clip;
    q.extra = v_extra;
    q.kinds = v_kinds;

    // 纹理附件：gl_FragCoord 的行号就是左上原点行号；默认帧缓冲需要翻转（canvas 自下而上合成）。
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));
#if AWAUI_SIMPLE == 4
    fragColor = filterPass(q, p, ip, u_coverage, u_lut);
#else
    uint shape = q.kinds.x;
    uint paintBits = q.kinds.y;
    float cov = 1.0;
    vec4 src;

#if !AWAUI_SIMPLE
    if (shape == 7u) {
        fragColor = filterPass(q, p, ip, u_coverage, u_lut);
        return;
    }
#endif
#if AWAUI_SIMPLE == 5
    src = texelFetch(u_coverage, ip + ivec2(q.tex.xy), 0);
    cov = q.color.x;
#else
    if (shape == 4u) {
        src = texelFetch(u_layer, ip + ivec2(q.tex.xy), 0);
        cov = q.color.x;
    } else {
        switch (shape) {
            case 0u: cov = rectCoverage(q.shape, p); break;
            case 1u:
            case 2u: {
                float outer = roundRectCoverage(q.shape, q.radiiX, q.radiiY, p);
                if (shape == 2u) {
                    float lw = q.tex.x - q.shape.x, lh = q.tex.y - q.shape.y;
                    vec4 irx = max(q.radiiX - lw, 0.0), iry = max(q.radiiY - lh, 0.0);
                    float inner = (q.tex.z > q.tex.x && q.tex.w > q.tex.y) ? roundRectCoverage(q.tex, irx, iry, p) : 0.0;
                    outer = clamp(outer - inner, 0.0, 1.0);
                }
                cov = applyAliasing(outer, paintBits);
                break;
            }
            case 3u: cov = texelFetch(u_coverage, ip + ivec2(q.tex.xy), 0).r; break;
            default: {
                // 内、外阴影共用一次模糊调用，减少驱动展开的代码。完全遮挡时跳过。
                bool outside = shape == 5u;
                float box = roundRectCoverage(q.paint0, q.paint1, q.tex, p);
                if (outside ? box >= 1.0 : box <= 0.0) cov = 0.0;
                else {
                    float shadow = shadowShape(q, p);
                    cov = outside ? shadow * (1.0 - box) : (1.0 - shadow) * box;
                }
                break;
            }
        }
        src = q.color;
#if AWAUI_SIMPLE != 1
        uint paint = paintBits & 15u;
        if (paint == 5u) src = imageColor(q, p, (paintBits >> 4) & 15u, u_lut);
#if AWAUI_PAINT
        else if (paint != 0u) src = gradientColor(q, p, paint, (paintBits >> 4) & 15u, u_lut);
#endif
#endif
    }
#endif
    if (q.clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(q.clip.xy), 0).r;
    if (q.clip.w != 0.0) {
        int idx = int(q.clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

#if AWAUI_SIMPLE == 5
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    fragColor = d + (src - d) * cov;
#elif !AWAUI_BLEND
    fragColor = src * cov;
#else
    uint blend = q.kinds.w;
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
#endif
#endif
}`,!!l,!!c,!!f,`#version 300 es
precision highp float;
precision highp int;

// GpuPerspectiveQuadInstance（128 字节）的字段，按 16 字节步长作为实例属性（每实例 8 个 vec4）
layout(location = 0) in vec4 a_v0;
layout(location = 1) in vec4 a_v1;
layout(location = 2) in vec4 a_v2;
layout(location = 3) in vec4 a_v3;
layout(location = 4) in vec4 a_vCoord;
layout(location = 5) in vec4 a_texClamp;
layout(location = 6) in vec4 a_clip;
layout(location = 7) in vec4 a_params;

uniform vec4 u_target;
uniform float u_flipY;

out vec2 v_uv;
out vec2 v_edge;
flat out vec4 v_texClamp;
flat out vec4 v_clip;
flat out vec4 v_params;

void main()
{
    int vid = gl_VertexID & 3;
    vec4 v;
    float vv;
    vec2 edge;
    if (vid == 0) {
        v = a_v0;
        vv = a_vCoord.x;
        edge = vec2(0.0, 0.0);
    } else if (vid == 1) {
        v = a_v1;
        vv = a_vCoord.y;
        edge = vec2(1.0, 0.0);
    } else if (vid == 2) {
        v = a_v2;
        vv = a_vCoord.z;
        edge = vec2(0.0, 1.0);
    } else {
        v = a_v3;
        vv = a_vCoord.w;
        edge = vec2(1.0, 1.0);
    }
    float w = max(v.w, 1e-6);
    float clipX = (v.x - u_target.x * w) * u_target.z - w;
    float clipY = (v.y - u_target.y * w) * u_target.w - w;
    if (u_flipY != 0.0) clipY = -clipY;
    gl_Position = vec4(clipX, clipY, 0.0, w);
    v_uv = vec2(v.z, vv);
    v_edge = edge;
    v_texClamp = a_texClamp;
    v_clip = a_clip;
    v_params = a_params;
}`,`#version 300 es
precision highp float;
precision highp int;

uniform vec4 u_target;
uniform vec4 u_dst;
uniform vec2 u_targetSize;
uniform float u_flipY;
uniform highp sampler2D u_coverage;  // 槽位 0
uniform highp sampler2D u_clip;      // 槽位 2
uniform highp sampler2D u_dstTex;    // 槽位 3
uniform highp sampler2D u_clips;     // 槽位 4：GpuClipShape 数组（4 × N 的 RGBA32F）

in vec2 v_uv;
in vec2 v_edge;
flat in vec4 v_texClamp;
flat in vec4 v_clip;
flat in vec4 v_params;

out vec4 fragColor;

float rectCoverage(vec4 r, vec2 p)
{
    vec2 lo = max(p - 0.5, r.xy);
    vec2 hi = min(p + 0.5, r.zw);
    vec2 o = max(hi - lo, 0.0);
    return o.x * o.y;
}

float halfPlaneCoverage(vec2 n, float s)
{
    float a = max(abs(n.x), abs(n.y));
    float b = min(abs(n.x), abs(n.y));
    float h = 0.5 * (a + b);
    if (s >= h) return 1.0;
    if (s <= -h) return 0.0;
    float k = 0.5 * (a - b);
    if (abs(s) <= k || b < 1e-6) return clamp(0.5 + s / max(a, 1e-6), 0.0, 1.0);
    float t = h - abs(s);
    float corner = t * t / (2.0 * a * b);
    return s > 0.0 ? 1.0 - corner : corner;
}

vec2 cornerRadius(vec4 r, vec4 rx, vec4 ry, vec2 p, out bool left, out bool top)
{
    left = p.x < (r.x + r.z) * 0.5;
    top = p.y < (r.y + r.w) * 0.5;
    if (top) return left ? vec2(rx.x, ry.x) : vec2(rx.y, ry.y);
    return left ? vec2(rx.w, ry.w) : vec2(rx.z, ry.z);
}

float roundRectCoverage(vec4 r, vec4 rx, vec4 ry, vec2 p)
{
    float base = rectCoverage(r, p);
    if (base <= 0.0) return 0.0;
    bool left, top;
    vec2 rad = cornerRadius(r, rx, ry, p, left, top);
    if (rad.x <= 0.0 || rad.y <= 0.0) return base;
    vec2 c = vec2(left ? r.x + rad.x : r.z - rad.x, top ? r.y + rad.y : r.w - rad.y);
    vec2 o = p - c;
    o = vec2(left ? -o.x : o.x, top ? -o.y : o.y);
    if (o.x <= 0.0 || o.y <= 0.0) return base;
    vec2 g = o / (rad * rad);
    float k1 = length(o / rad);
    float k2 = length(g);
    if (k2 <= 0.0) return base;
    float dist = k1 * (k1 - 1.0) / k2;
    vec2 n = g / k2;
    return min(base, halfPlaneCoverage(n, -dist));
}

float hardLight(float cs, float cb) { return cs <= 0.5 ? cb * 2.0 * cs : cb + (2.0 * cs - 1.0) - cb * (2.0 * cs - 1.0); }

float softLight(float cs, float cb)
{
    if (cs <= 0.5) return cb - (1.0 - 2.0 * cs) * cb * (1.0 - cb);
    float d = cb <= 0.25 ? ((16.0 * cb - 12.0) * cb + 4.0) * cb : sqrt(cb);
    return cb + (2.0 * cs - 1.0) * (d - cb);
}

float luminosity(vec3 c) { return 0.3 * c.x + 0.59 * c.y + 0.11 * c.z; }
float saturation(vec3 c) { return max(c.x, max(c.y, c.z)) - min(c.x, min(c.y, c.z)); }

vec3 clipColor(vec3 c)
{
    float l = luminosity(c);
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (n < 0.0) c = vec3(l) + (c - vec3(l)) * (l / (l - n));
    if (x > 1.0) c = vec3(l) + (c - vec3(l)) * ((1.0 - l) / (x - l));
    return c;
}

vec3 setLuminosity(vec3 c, float l) { return clipColor(c + vec3(l - luminosity(c))); }

vec3 setSaturation(vec3 c, float s)
{
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (!(x > n)) return vec3(0.0);
    float k = s / (x - n);
    return vec3(c.x == n ? 0.0 : (c.x == x ? s : (c.x - n) * k),
                c.y == n ? 0.0 : (c.y == x ? s : (c.y - n) * k),
                c.z == n ? 0.0 : (c.z == x ? s : (c.z - n) * k));
}

vec3 nonSeparable(vec3 cs, vec3 cb, uint mode)
{
    if (mode == 17u) return setLuminosity(setSaturation(cs, saturation(cb)), luminosity(cb));
    if (mode == 18u) return setLuminosity(setSaturation(cb, saturation(cs)), luminosity(cb));
    if (mode == 19u) return setLuminosity(cs, luminosity(cb));
    return setLuminosity(cb, luminosity(cs));
}

float blendChannel(float cs, float cb, float sa, float da, uint mode)
{
    float Cs = sa > 0.0 ? cs / sa : 0.0;
    float Cb = da > 0.0 ? cb / da : 0.0;
    float b;
    switch (mode) {
        case 6u: b = Cs * Cb; break;
        case 7u: b = Cs + Cb - Cs * Cb; break;
        case 8u: b = hardLight(Cb, Cs); break;
        case 9u: b = min(Cs, Cb); break;
        case 10u: b = max(Cs, Cb); break;
        case 11u: b = Cb <= 0.0 ? 0.0 : (Cs >= 1.0 ? 1.0 : min(1.0, Cb / (1.0 - Cs))); break;
        case 12u: b = Cb >= 1.0 ? 1.0 : (Cs <= 0.0 ? 0.0 : 1.0 - min(1.0, (1.0 - Cb) / Cs)); break;
        case 13u: b = hardLight(Cs, Cb); break;
        case 14u: b = softLight(Cs, Cb); break;
        case 15u: b = abs(Cs - Cb); break;
        case 16u: b = Cs + Cb - 2.0 * Cs * Cb; break;
        default: b = Cs; break;
    }
    return cs * (1.0 - da) + cb * (1.0 - sa) + sa * da * b;
}

vec4 blendModes(vec4 s, vec4 d, uint mode)
{
    switch (mode) {
        case 0u: return s + d * (1.0 - s.w);
        case 1u: return s;
        case 2u: return vec4(0.0);
        case 3u: return d * s.w;
        case 4u: return d * (1.0 - s.w);
        case 5u: return min(vec4(1.0), s + d);
        case 21u: return s * d.w;
        case 22u: return s * (1.0 - d.w);
        case 23u: return s * d.w + d * (1.0 - s.w);
        case 24u: return d + s * (1.0 - d.w);
        case 25u: return d * s.w + s * (1.0 - d.w);
        case 26u: return s * (1.0 - d.w) + d * (1.0 - s.w);
        default: break;
    }
    float sa = s.w, da = d.w;
    if (mode >= 17u && mode <= 20u) {
        vec3 Cs = vec3(sa > 0.0 ? s.x / sa : 0.0, sa > 0.0 ? s.y / sa : 0.0, sa > 0.0 ? s.z / sa : 0.0);
        vec3 Cb = vec3(da > 0.0 ? d.x / da : 0.0, da > 0.0 ? d.y / da : 0.0, da > 0.0 ? d.z / da : 0.0);
        vec3 b = nonSeparable(Cs, Cb, mode);
        return vec4(s.xyz * (1.0 - da) + d.xyz * (1.0 - sa) + (sa * da) * b, sa + da - sa * da);
    }
    return vec4(blendChannel(s.x, d.x, sa, da, mode),
                blendChannel(s.y, d.y, sa, da, mode),
                blendChannel(s.z, d.z, sa, da, mode),
                sa + da - sa * da);
}

void main()
{
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));

    vec2 lo = v_texClamp.xy, hi = v_texClamp.zw;
    uint flags = uint(v_params.z + 0.5);
    vec4 src;
    if ((flags & 1u) == 0u) {
        src = texelFetch(u_coverage, ivec2(clamp(floor(v_uv), lo, hi)), 0);
    } else {
        vec2 f = v_uv - 0.5;
        vec2 i0 = floor(f);
        vec2 t = clamp(f - i0, 0.0, 1.0);
        ivec2 a = ivec2(clamp(i0, lo, hi));
        ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
        vec4 c00 = texelFetch(u_coverage, ivec2(a.x, a.y), 0);
        vec4 c10 = texelFetch(u_coverage, ivec2(b.x, a.y), 0);
        vec4 c01 = texelFetch(u_coverage, ivec2(a.x, b.y), 0);
        vec4 c11 = texelFetch(u_coverage, ivec2(b.x, b.y), 0);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        src = top + (bottom - top) * t.y;
    }
    if ((flags & 2u) != 0u) {
        src.rgb *= src.a;
    }

    float cov = v_params.x;
    if (v_params.w != 0.0) {
        vec2 edgeDist = min(v_edge, vec2(1.0) - v_edge);
        vec2 fw = max(fwidth(v_edge), vec2(1e-6));
        vec2 ea = clamp(edgeDist / fw + 0.5, 0.0, 1.0);
        cov *= ea.x * ea.y;
    }

    if (v_clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(v_clip.xy), 0).r;
    if (v_clip.w != 0.0) {
        int idx = int(v_clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

    uint blend = uint(v_params.y + 0.5);
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
}`)){let u=this.canvasHandle,m=Me.tJt(),p=(Xi(u,`#version 300 es
precision highp float;
precision highp int;

// GpuTriangleInstance（144 字节）的字段，按 16 字节步长作为实例属性（每实例 9 个 vec4，#324）
layout(location = 0) in vec4 a_v0;
layout(location = 1) in vec4 a_v1;
layout(location = 2) in vec4 a_v2;
layout(location = 3) in vec4 a_c0;
layout(location = 4) in vec4 a_c1;
layout(location = 5) in vec4 a_c2;
layout(location = 6) in vec4 a_texClamp;
layout(location = 7) in vec4 a_clip;
layout(location = 8) in vec4 a_params;

uniform vec4 u_target;
uniform float u_flipY;

out vec4 v_color;
out vec2 v_uv;
flat out vec4 v_texClamp;
flat out vec4 v_clip;
flat out vec4 v_params;

void main()
{
    int vid = gl_VertexID;
    vec4 v;
    vec4 c;
    if (vid == 0) { v = a_v0; c = a_c0; }
    else if (vid == 1) { v = a_v1; c = a_c1; }
    else { v = a_v2; c = a_c2; }
    float clipX = (v.x - u_target.x) * u_target.z - 1.0;
    float clipY = (v.y - u_target.y) * u_target.w - 1.0;
    if (u_flipY != 0.0) clipY = -clipY;
    gl_Position = vec4(clipX, clipY, 0.0, 1.0);
    v_color = c;
    v_uv = v.zw;
    v_texClamp = a_texClamp;
    v_clip = a_clip;
    v_params = a_params;
}`,m)|0)!==0?1:0,d=Ki(this.canvasHandle),y=this.Y5,S=new Wt((d|0)<=0?4096:d,0,0,0,0,1,0,0);S.tut(p),s(y).oHe=S,e=this.Y5}else s(this.Y5).ReleaseWithoutContext(),e=null}finally{C(o)}}catch(a){if(R(o,a)===0)s(this.Y5).ReleaseWithoutContext(),e=null;else throw a}}}}finally{C(i)}}catch(o){if(R(i,o)===1){let l=o;this.Wt=-2,this.Y5=null,Ce(this.$builder,l);return}else throw o}}this.Wt=-2,this.Y5=null,$e(this.$builder,e)}};b(new URL("./AwAUI/Rhi/WebGL/WebGLDevice.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice",jt.prototype,null,[],!1],["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice/<TryCreateAsync>d__17",Pr.prototype,Pr.ue,[],!1]],[],[],["../../Render/Rhi/GpuDevice.js","./Interop/WebGLCallbacks.js","./WebGLCommandList.js","./WebGLEncoder.js","./WebGLResources.js","./WebGLShaderSources.js","./WebGLSwapchain.js"],null);function Ha(t){return F($(Uint8Array),t,"System.Byte",null)}var Be=class t{static $storages_devices=null;static get s_devices(){return t.ee(),t.$storages_devices}static set s_devices(e){t.ee(),t.$storages_devices=e}static $storages_gate=null;static get s_gate(){return t.ee(),t.$storages_gate}static set s_gate(e){t.ee(),t.$storages_gate=e}static Register(e,n){let r=t.s_gate;We(r);{let i=null;try{ln(t.s_devices,e,n,"System.Int32")}catch(o){throw i=N(o),o}finally{ze(r),i!==null&&W(i)}}}static Unregister(e,n){let r,i=t.s_gate;We(i);{let o=null;try{de(t.s_devices,e,g(()=>r,a=>{r=a}),null,"System.Int32")&&r===n&&sn(t.s_devices,e,"System.Int32")}catch(a){throw o=N(a),a}finally{ze(i),o!==null&&W(o)}}}static OnContextLost(e){let n,r=t.s_gate;We(r);{let i=null;try{de(t.s_devices,e,g(()=>n,o=>{n=o}),null,"System.Int32")}catch(o){throw i=N(o),o}finally{ze(r),i!==null&&W(i)}}(n??null)!==null&&jt.prototype.HandleContextLost.call(n)}static OnContextRestored(e){let n,r=t.s_gate;We(r);{let i=null;try{de(t.s_devices,e,g(()=>n,o=>{n=o}),null,"System.Int32")}catch(o){throw i=N(o),o}finally{ze(r),i!==null&&W(i)}}(n??null)!==null&&jt.prototype.HandleContextRestored.call(n)}};b(new URL("./AwAUI/Rhi/WebGL/Interop/WebGLCallbacks.js",import.meta.url).href,[],[],[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.Interop.WebGLCallbacks",Be,[["s_devices","$storages_devices",!1],["s_gate","$storages_gate",!1]]]],["../WebGLDevice.js"],()=>{Be.ee=()=>{Be.ee=()=>{};try{je(new URL("./AwAUI/Rhi/WebGL/Interop/WebGLCallbacks.js",import.meta.url).href,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.Interop.WebGLCallbacks",()=>{Be.s_gate=wa(),Be.s_devices=an("System.Collections.Generic.Dictionary<System.Int32, [AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice>","System.Collections.Generic.KeyValuePair<System.Int32, [AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice>")})}catch(t){let e=Qe("[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.Interop.WebGLCallbacks",t);throw Be.ee=()=>{throw e},e}}});var Qi=null;function _g(t){return Rl(t,1)}function _r(t){if(Nn(t))return t.href;throw I(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"This operation is not supported for a relative URI.",null,null)}function Ka(t){let e=new Array;return e.push("System.UriFormatException"),e.push("System.FormatException"),e.push("System.SystemException"),e.push("System.Exception"),e.push("System.Object"),I(e,t,null,null)}function Bg(t,e){let n,r;if((t??null)===null)throw I(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"baseUri");if(!Nn(t))throw I(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"baseUri");let i=Ja(e??"",_r(t))??(r=Ka("Invalid URI: The format of the URI could not be determined."),n=s(r),(()=>{throw n})());return Ji(i,i.href,0)}function Rl(t,e){if((t??null)===null)throw I(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"uriString");let n=Xa(t,e);if((n??null)!==null)return n;throw s(Ka((e|0)===2?"A relative URI cannot be created because the 'uriString' parameter represents an absolute URI.":/^(?:https?|wss?|ftp):/i.test(t)?"Invalid URI: The hostname could not be parsed.":"Invalid URI: The format of the URI could not be determined."))}function Va(t){return(t|0)>=48&&(t|0)<=57?t-48|0:(t|=32,(t|0)<97||(t|0)>102?-1:t-87|0)}function Nn(t){let e=$a(t);return(e??null)===null||(e.Relative|0)===0?1:0}function Ya(t,e){if((e|0)>s(t).length-3||(Pe(t,e)|0)!==37)return-1;let n=Va(Pe(t,e+1|0)),r=Va(Pe(t,e+2|0));return n>=0&&r>=0?n*16+r|0:-1}function Lg(t){let e=$a(t);return((e??null)===null?null:e.Original)??_r(t)}function Xa(t,e){if(e>>>0>2)throw I(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Enum value was out of legal range.",null,"uriKind");let n=t.trim(),r=/^[a-z]:[\\/]/i.test(n),i=/^[a-z][a-z0-9+.-]*:/i.test(n);if(r)n="file:///"+(n??"");else if(!i&&(e|0)===1&&n.startsWith("/"))n="file://"+(n??"");else{if(!i)return(e|0)!==1?Ji({},t,1):null;if(/^(?:https?|wss?|ftp):/i.test(n)&&(n.indexOf("://")|0)!==(n.indexOf(":")|0))return null}if((e|0)===2)return null;let o=Ja(n,null);return(o??null)===null?null:Ji(o,t,0)}function Ji(t,e,n){Eo(t,"System.Uri|System.ISpanFormattable|System.IFormattable|System.IEquatable<System.Uri>|System.Runtime.Serialization.ISerializable|System.Object");let r=Qi??=new WeakMap,i={Original:e,Relative:n};return r.set(t,i),t}function pn(t){if(!Nn(t))throw I(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"This operation is not supported for a relative URI.",null,null);let e=t.protocol,n=e.length-1|0;return e.slice(0,0+(n|0))}function $a(t){if((t??null)===null)throw I(["System.NullReferenceException","System.SystemException","System.Exception","System.Object"],"Object reference not set to an instance of an object.",null,null);return(Qi??null)===null?null:Qi.get(t)}function Qa(t,e,n){let r=n,i=(t??null)===null?null:Xa(t,e);return r.set(i),(n.get()??null)!==null?1:0}function Ja(t,e){{let n=D(r=>0);try{try{return new URL(t,e??void 0)}finally{C(n)}}catch(r){if(R(n,r)===0)return null;throw r}}}function hn(t){if((t??null)===null)throw I(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"stringToUnescape");if(!t.includes("%"))return t;{let e=D(n=>0);try{try{return globalThis.decodeURIComponent(t)}finally{C(e)}}catch(n){if(R(e,n)===0)return Tl(t);throw n}}}function Tl(t){let e,n,r,i="",o=0,a=0;for(;(a+2|0)<s(t).length;){t:{e:{r:{n:{if((Pe(t,a)|0)!==37)break t;if(e=Ya(t,a),n=e<0?1:0,!n){if(e<194){if(e>=128)break n}else if(e>244)break n;r=0;break r}break e}r=1}n=r}if(n)break t;let c=e<128?1:e<224?2:e>=240?4:3,f=c!==1?e&127>>c:e;for(let u=1;u<c;u++){let m=Ya(t,a+3*u|0);if(m<128||m>191){f=-1;break}f=f<<6|m&63}if(f>=0&&f<=1114111&&!(f>=55296&&f<=57343)&&!(c===3&&f<2048)&&!(c===4&&f<65536)){let u=a-o|0;i=(i??"")+(t.slice(o|0,(o|0)+(u|0))??"")+(Re.ConvertFromUtf32(f)??""),o=a+3*c|0,a=o-1|0}break t}a=a+1|0}let l=s(t).length-o|0;return(i??"")+(t.slice(o|0,(o|0)+(l|0))??"")}var Pl,_l,Bl,Ll,Fl,Za,Gl,kl,Ol,Ml,ql,Nl,Wl,zl,jl,Hl,Vl,Yl,Kl,Xl,$l,Ql,Jl,Zl,ec,tc,nc,rc,ic,oc,ac,sc,lc,cc,uc,fc,mc,pc,hc,dc,yc,Ac,vc,wc,gc,bc,xc,Sc,Ic,Cc,Ec,Uc,Dc,Rc,Tc,Pc,_c,Bc,Lc,Fc,Gc,kc,Oc,Mc,qc,Nc,Wc,zc,jc,Hc,Vc,Yc,Kc,Xc,$c,Qc,Jc,Zc,eu,tu,nu,ru,iu,ou,au,su,lu,cu,uu,fu,mu,pu,hu,du,yu,Au,vu,wu,gu,bu,xu,Su,Iu,Cu,Eu,Uu,Du,Ru,Tu,Pu,_u,Bu,Lu,Fu,Gu,ku,Ou,Mu,qu,Nu,Wu,zu,ju,Hu,Vu,Yu,Ku,Xu,$u,Qu,Ju,Zu,ef,tf,nf,rf,of,af,sf,lf,cf,uf,ff,mf,pf,hf,df,yf,Af,vf,wf,gf,bf,xf,Sf,If,Cf,Ef,Uf,Df,Rf,Tf,Pf,_f,Bf,Lf,Ff,Gf,kf,Of,Mf,qf,Nf,Wf,zf,jf,Hf,Vf,Yf,Kf,Xf,$f,Qf,Jf,Zf,em,tm,nm,rm,im,om,am,sm,lm,cm,um,fm,mm,pm,hm,dm,ym,Am,vm,wm,gm,bm,xm,Sm,Im,Cm,Em,Um,Dm,Rm,Tm,Pm,_m,Bm,Lm,Fm,Gm,km,Om,Mm,qm,Nm,Wm,zm,jm,Hm,Vm,Ym,Km,Xm,$m,Qm,Jm,Zm,ep,tp,np,rp,ip,op,ap,sp,lp,cp,up,fp,mp,pp,hp,dp,yp,Ap,vp,wp,gp,bp,xp,Sp,Ip,Cp,Ep,Up,Dp,Rp,Tp,Pp,_p,Bp,Lp,Fp,Gp,kp,Op,Mp,qp,Np,Wp,zp,jp,Hp,Vp,Yp,Kp,Xp,$p,Qp,Jp,Zp,eh,th,nh,rh,ih,oh,ah,sh,lh,ch,uh,fh,mh,ph,hh,dh,yh,Ah,vh,wh,gh,bh,xh,Sh,Ih,Ch,Eh,Uh,Dh,Rh,Th,Ph,_h,Bh,Lh,Fh,Gh,kh,Oh,Mh,qh,Nh,Wh,zh,jh,Hh,Vh,Yh,Kh,Xh,$h,Qh,Jh,Zh,ed,td,nd,rd,id,od,ad,sd,ld,cd,ud,fd,md,pd,hd,dd,yd,Ad,vd,wd,gd,bd,xd,Sd,Id,Cd,Ed,Ud,Dd,Rd,Td,Pd,_d,Bd,Ld,Fd,Gd,kd,Od,Md,qd,Nd,Wd,zd,jd,Hd,Vd,Yd,Kd,Xd,$d,Qd,Jd,Zd,e0,t0,n0,r0,i0,o0,a0,s0,l0,c0,u0,f0,m0,p0,h0,d0,y0,A0,v0,w0,g0,b0,x0,S0,I0,C0,E0,U0,D0,R0,T0,P0,_0,B0,L0,F0,G0,k0,O0,M0,q0,N0,W0,z0,j0,H0,V0,Y0,K0,X0,$0,Q0,J0,Z0,ey,ty,ny,ry,iy,oy,ay,sy,ly,cy,uy,fy,my,py,hy,dy,yy,Ay,vy,wy,gy,by,xy,Sy,Iy,Cy,Ey,Uy,Dy,Ry,Ty,Py,_y,By,Ly,Fy,Gy,ky,Oy,es,My,qy,Ny,Wy,zy,jy,Hy,Vy,Yy,Ky,Xy,$y,Qy,Jy,Zy,eA,tA,nA,rA,iA,oA,aA,sA,lA,cA,uA,fA,mA,pA,hA,dA,yA,AA,vA,wA,gA,bA,xA,SA,IA,CA,EA,UA,DA,RA,Br=new Map([["introduction",()=>import("./page-introduction-RJC3Y4B5.js").then(t=>{({IntroductionDoc:Vy}=t)})],["components",()=>import("./page-components-5FMV5LTP.js").then(t=>{({ComponentsIndexDoc:Dc}=t)})],["accordion",()=>import("./page-accordion-OR6H3VQ7.js").then(t=>{({AccordionPreview:Pl,DemoAccordionBasic:Bc,DemoAccordionMultiple:kc,DemoAccordionDisabled:Gc,DemoAccordionBorders:Lc,DemoAccordionCard:Fc,DemoAccordionRtl:Oc}=t)})],["alert",()=>import("./page-alert-SCMRZ4IW.js").then(t=>{({AlertPreview:ic,DemoAlertBasic:$c,DemoAlertDestructive:Jc,DemoAlertActionExample:Xc,DemoAlertColors:Qc,DemoAlertRtl:ou}=t)})],["alert-dialog",()=>import("./page-alert-dialog-DIG5LDA6.js").then(t=>{({AlertDialogPreview:rc,DemoAlertDialogBasic:Zc,DemoAlertDialogSmall:nu,DemoAlertDialogWithMedia:iu,DemoAlertDialogSmallWithMedia:ru,DemoAlertDialogDestructive:eu,DemoAlertDialogRtl:tu}=t)})],["aspect-ratio",()=>import("./page-aspect-ratio-UQRIDAAV.js").then(t=>{({AspectRatioPreview:oc,DemoAspectRatioSquare:lu,DemoAspectRatioPortrait:au,DemoAspectRatioRtl:su}=t)})],["attachment",()=>import("./page-attachment-2TSLMYXQ.js").then(t=>{({AttachmentPreview:ac,DemoAttachmentImage:uu,DemoAttachmentStates:mu,DemoAttachmentSizes:fu,DemoAttachmentGroupDemo:cu,DemoAttachmentTriggerDemo:pu}=t)})],["avatar",()=>import("./page-avatar-CKL6URDW.js").then(t=>{({AvatarPreview:sc,DemoAvatarBasic:du,DemoAvatarWithBadge:xu,DemoAvatarBadgeIconExample:hu,DemoAvatarGroupExample:wu,DemoAvatarGroupCountExample:Au,DemoAvatarGroupCountIconExample:vu,DemoAvatarSizeExample:bu,DemoAvatarDropdown:yu,DemoAvatarRtl:gu}=t)})],["badge",()=>import("./page-badge-YTZ3A63Z.js").then(t=>{({BadgePreview:lc,DemoBadgeVariants:Eu,DemoBadgeWithIconLeft:Uu,DemoBadgeWithSpinner:Du,DemoBadgeAsLink:Su,DemoBadgeCustomColors:Iu,DemoBadgeRtl:Cu}=t)})],["breadcrumb",()=>import("./page-breadcrumb-3LQPBG6S.js").then(t=>{({BreadcrumbPreview:mc,DemoBreadcrumbBasic:Ru,DemoBreadcrumbSeparatorDemo:Lu,DemoBreadcrumbDropdown:Tu,DemoBreadcrumbEllipsisDemo:Pu,DemoBreadcrumbLinkDemo:_u,DemoBreadcrumbRtl:Bu}=t)})],["bubble",()=>import("./page-bubble-TV2DIQOR.js").then(t=>{({BubblePreview:pc,DemoBubbleVariantsDemo:Wu,DemoBubbleAlignmentDemo:Fu,DemoBubbleGroupDemo:ku,DemoBubbleLinkButtonDemo:Ou,DemoBubbleReactionsDemo:qu,DemoBubbleCollapsible:Gu,DemoBubbleTooltipDemo:Nu,DemoBubblePopoverDemo:Mu}=t)})],["button",()=>import("./page-button-47KMYDGQ.js").then(t=>{({ButtonPreview:dc,DemoButtonSize:mf,DemoButtonDefault:ju,DemoButtonOutline:lf,DemoButtonSecondary:ff,DemoButtonGhost:Vu,DemoButtonDestructive:Hu,DemoButtonLink:sf,DemoButtonIcon:af,DemoButtonWithIcon:hf,DemoButtonRounded:cf,DemoButtonSpinner:pf,DemoButtonGroup:Yu,DemoButtonAsChild:zu,DemoButtonRtl:uf}=t)})],["button-group",()=>import("./page-button-group-RGQYP65O.js").then(t=>{({ButtonGroupPreview:hc,DemoButtonGroupOrientation:Ju,DemoButtonGroupSize:rf,DemoButtonGroupNested:Qu,DemoButtonGroupSeparatorDemo:nf,DemoButtonGroupSplit:of,DemoButtonGroupInput:Xu,DemoButtonGroupInputGroup:$u,DemoButtonGroupDropdown:Ku,DemoButtonGroupSelect:tf,DemoButtonGroupPopover:Zu,DemoButtonGroupRtl:ef}=t)})],["calendar",()=>import("./page-calendar-LKTVDPIG.js").then(t=>{({CalendarPreview:Ac,DemoCalendarHijri:wf,DemoCalendarBasic:df,DemoCalendarRange:gf,DemoCalendarCaption:Af,DemoCalendarWithPresets:Sf,DemoCalendarWithTime:If,DemoCalendarBookedDates:yf,DemoCalendarCustomDays:vf,DemoCalendarWeekNumbers:xf,DemoCalendarRtl:bf}=t)})],["card",()=>import("./page-card-6GMAIYH7.js").then(t=>{({CardPreview:vc,DemoCardSmall:Df,DemoCardSpacing:Rf,DemoCardEdgeToEdge:Cf,DemoCardImage:Ef,DemoCardRtl:Uf}=t)})],["carousel",()=>import("./page-carousel-KOPWBLF7.js").then(t=>{({CarouselPreview:gc,DemoCarouselSize:Lf,DemoCarouselSpacing:Ff,DemoCarouselOrientation:Pf,DemoCarouselDApiDemo:Tf,DemoCarouselPlugin:_f,DemoCarouselRtl:Bf}=t)})],["chart",()=>import("./page-chart-3BQ6XWXH.js").then(t=>{({ChartPreview:bc,DemoChartExample:qf,DemoChartBarDemoGrid:kf,DemoChartBarDemoAxis:Gf,DemoChartBarDemoTooltip:Mf,DemoChartBarDemoLegend:Of,DemoChartTooltipDemo:Wf,DemoChartRtl:Nf}=t)})],["checkbox",()=>import("./page-checkbox-L3XOXPZU.js").then(t=>{({CheckboxPreview:Sc,DemoCheckboxInvalid:Kf,DemoCheckboxBasic:zf,DemoCheckboxDescription:jf,DemoCheckboxDisabled:Hf,DemoCheckboxGroup:Vf,DemoCheckboxInTable:Yf,DemoCheckboxRtl:Xf}=t)})],["code-block",()=>import("./page-code-block-2NHIQNM7.js").then(t=>{({CodeBlockPreview:Ic,DemoCodeBlockBasic:Jf,DemoCodeBlockHeaderExample:rm,DemoCodeBlockActionsExample:$f,DemoCodeBlockFloatingActions:nm,DemoCodeBlockLineNumbers:lm,DemoCodeBlockStartLine:hm,DemoCodeBlockWrap:wm,DemoCodeBlockHighlightedLines:om,DemoCodeBlockDiff:tm,DemoCodeBlockHeight:im,DemoCodeBlockShowMore:mm,DemoCodeBlockMaxHeight:um,DemoCodeBlockSize:pm,DemoCodeBlockDestructive:em,DemoCodeBlockTrace:Am,DemoCodeBlockTabs:ym,DemoCodeBlockChat:Zf,DemoCodeBlockTypeset:vm,DemoCodeBlockRtl:fm,DemoCodeBlockHighlighting:am,DemoCodeBlockLanguages:sm,DemoCodeBlockAnsi:Qf,DemoCodeBlockStreaming:dm,DemoCodeBlockMarkdown:cm}=t)})],["collapsible",()=>import("./page-collapsible-VHGYDX2X.js").then(t=>{({CollapsiblePreview:Cc,DemoCollapsibleBasic:gm,DemoCollapsibleSettings:Sm,DemoCollapsibleFileTree:bm,DemoCollapsibleRtl:xm}=t)})],["combobox",()=>import("./page-combobox-OECSX6N3.js").then(t=>{({ComboboxPreview:Ec,DemoComboboxBasic:Cm,DemoComboboxMultiple:Rm,DemoComboboxWithClear:_m,DemoComboboxWithGroupsAndSeparator:Lm,DemoComboboxWithCustomItems:Bm,DemoComboboxInvalid:Dm,DemoComboboxDisabled:Em,DemoComboboxAutoHighlight:Im,DemoComboboxPopup:Tm,DemoComboboxInputGroup:Um,DemoComboboxRtl:Pm}=t)})],["command",()=>import("./page-command-D6AJNPZO.js").then(t=>{({CommandPreview:Uc,DemoCommandBasic:Fm,DemoCommandWithShortcuts:Mm,DemoCommandWithGroups:Om,DemoCommandManyItems:Gm,DemoCommandRtl:km}=t)})],["context-menu",()=>import("./page-context-menu-AJTWL7BP.js").then(t=>{({ContextMenuPreview:Rc,DemoContextMenuBasic:qm,DemoContextMenuSubmenu:Km,DemoContextMenuShortcuts:Ym,DemoContextMenuGroups:zm,DemoContextMenuIcons:jm,DemoContextMenuCheckboxes:Nm,DemoContextMenuRadio:Hm,DemoContextMenuDestructive:Wm,DemoContextMenuRtl:Vm}=t)})],["data-table",()=>import("./page-data-table-6GELUBMI.js").then(t=>{({DataTablePreview:Pc,DemoDataTableColumnHeader:Xm,DemoDataTablePagination:$m,DemoDataTableViewOptions:Jm,DemoDataTableRtl:Qm}=t)})],["date-picker",()=>import("./page-date-picker-SR7PQCDG.js").then(t=>{({DatePickerPreview:_c,DemoDatePickerSimple:rp,DemoDatePickerWithRange:op,DemoDatePickerBirth:Zm,DemoDatePickerInput:ep,DemoDatePickerTime:ip,DemoDatePickerNaturalLanguage:tp,DemoDatePickerRtl:np}=t)})],["dialog",()=>import("./page-dialog-ZDPTU6WE.js").then(t=>{({DialogPreview:Ly,DemoDialogCloseButton:ap,DemoDialogNoCloseButton:sp,DemoDialogStickyFooter:up,DemoDialogScrollableContent:cp,DemoDialogRtl:lp}=t)})],["direction",()=>import("./page-direction-K563NQER.js").then(t=>{({DirectionPreview:Fy}=t)})],["drawer",()=>import("./page-drawer-YOELN4XP.js").then(t=>{({DrawerPreview:Gy,DemoDrawerScrollableContent:pp,DemoDrawerWithSides:hp,DemoDrawerDialogDemo:fp,DemoDrawerRtl:mp}=t)})],["dropdown-menu",()=>import("./page-dropdown-menu-IQCVQSM6.js").then(t=>{({DropdownMenuPreview:ky,DemoDropdownMenuBasic:yp,DemoDropdownMenuSubmenu:Ep,DemoDropdownMenuShortcuts:Cp,DemoDropdownMenuIcons:bp,DemoDropdownMenuCheckboxes:Ap,DemoDropdownMenuCheckboxesIcons:vp,DemoDropdownMenuRadioGroupDemo:xp,DemoDropdownMenuRadioIcons:Sp,DemoDropdownMenuDestructive:gp,DemoDropdownMenuAvatar:dp,DemoDropdownMenuComplex:wp,DemoDropdownMenuRtl:Ip}=t)})],["empty",()=>import("./page-empty-YPCMOUH7.js").then(t=>{({EmptyPreview:Oy,DemoEmptyOutline:Pp,DemoEmptyMuted:Tp,DemoEmptyAvatar:Up,DemoEmptyAvatarGroup:Dp,DemoEmptyInputGroup:Rp,DemoEmptyRtl:_p}=t)})],["field",()=>import("./page-field-ZP7FFHBU.js").then(t=>{({FieldPreview:es,DemoFieldInput:kp,DemoFieldTextarea:jp,DemoFieldSelect:Np,DemoFieldSlider:Wp,DemoFieldCheckbox:Bp,DemoFieldRadio:Op,DemoFieldSwitch:zp,DemoFieldChoiceCard:Lp,DemoFieldResponsive:Mp,DemoFieldFieldset:Fp,DemoFieldGroupExample:Gp,DemoFieldRtl:qp}=t)})],["form",()=>import("./page-form-RCJDHGA3.js").then(t=>{({FormPreview:My}=t)})],["hover-card",()=>import("./page-hover-card-3YQB2SUG.js").then(t=>{({HoverCardPreview:Wy,DemoHoverCardSides:Vp,DemoHoverCardRtl:Hp}=t)})],["input",()=>import("./page-input-BVE7LXTY.js").then(t=>{({InputPreview:Hy,DemoInputBasic:Kp,DemoInputField:Qp,DemoInputFieldgroup:Jp,DemoInputDisabled:$p,DemoInputInvalid:Ah,DemoInputFile:Zp,DemoInputInline:dh,DemoInputGrid:th,DemoInputRequired:Uh,DemoInputBadge:Yp,DemoInputInputGroup:yh,DemoInputButtonGroup:Xp,DemoInputForm:eh,DemoInputRtl:Dh}=t)})],["input-group",()=>import("./page-input-group-7XCKJL66.js").then(t=>{({InputGroupPreview:zy,DemoInputGroupInlineStart:ch,DemoInputGroupInlineEnd:lh,DemoInputGroupBlockStart:rh,DemoInputGroupBlockEnd:nh,DemoInputGroupIcon:sh,DemoInputGroupTextExample:ph,DemoInputGroupButtonExample:ih,DemoInputGroupKbd:uh,DemoInputGroupDropdown:ah,DemoInputGroupSpinner:mh,DemoInputGroupTextareaExample:hh,DemoInputGroupCustom:oh,DemoInputGroupRtl:fh}=t)})],["input-otp",()=>import("./page-input-otp-W2IRDTI7.js").then(t=>{({InputOTPPreview:jy,DemoInputOTPPattern:Ih,DemoInputOTPWithSeparator:Eh,DemoInputOTPDisabled:gh,DemoInputOTPControlled:wh,DemoInputOTPInvalid:Sh,DemoInputOTPFourDigits:xh,DemoInputOTPAlphanumeric:vh,DemoInputOTPForm:bh,DemoInputOTPRtl:Ch}=t)})],["item",()=>import("./page-item-BJXHQN2O.js").then(t=>{({ItemPreview:Yy,DemoItemVariant:Oh,DemoItemSizeDemo:kh,DemoItemIcon:Bh,DemoItemAvatar:Rh,DemoItemImage:Lh,DemoItemGroupExample:Ph,DemoItemHeaderDemo:_h,DemoItemLink:Fh,DemoItemDropdown:Th,DemoItemRtl:Gh}=t)})],["kbd",()=>import("./page-kbd-MB454UUE.js").then(t=>{({KbdPreview:Ky,DemoKbdGroupExample:qh,DemoKbdButton:Mh,DemoKbdTooltip:zh,DemoKbdInputGroup:Nh,DemoKbdRtl:Wh}=t)})],["label",()=>import("./page-label-LCONYID7.js").then(t=>{({LabelPreview:Xy,FieldPreview:es,DemoLabelRtl:jh}=t)})],["marker",()=>import("./page-marker-LMFNV6EC.js").then(t=>{({MarkerPreview:Qy,DemoMarkerVariantsDemo:Qh,DemoMarkerStatusDemo:$h,DemoMarkerShimmerDemo:Xh,DemoMarkerSeparatorDemo:Kh,DemoMarkerBorderDemo:Hh,DemoMarkerIconDemo:Vh,DemoMarkerLinkButtonDemo:Yh}=t)})],["menubar",()=>import("./page-menubar-BVEJ6TZP.js").then(t=>{({MenubarPreview:Jy,DemoMenubarCheckbox:Jh,DemoMenubarRadio:ed,DemoMenubarSubmenu:nd,DemoMenubarIcons:Zh,DemoMenubarRtl:td}=t)})],["message",()=>import("./page-message-PNRH3MFA.js").then(t=>{({MessagePreview:Zy,DemoMessageAvatarDemo:od,DemoMessageGroupDemo:ad,DemoMessageHeaderFooterDemo:sd,DemoMessageActionsDemo:rd,DemoMessageAttachmentDemo:id}=t)})],["message-scroller",()=>import("./page-message-scroller-YVK5BIWD.js").then(t=>{({MessageScrollerPreview:eA,DemoMessageScrollerAnchoring:ld,DemoMessageScrollerGroupChat:fd,DemoMessageScrollerPreviousContext:hd,DemoMessageScrollerStreaming:yd,DemoMessageScrollerOpeningPosition:pd,DemoMessageScrollerLoadHistory:md,DemoMessageScrollerAnimation:cd,DemoMessageScrollerCommands:ud,DemoMessageScrollerVisibility:Ad,DemoMessageScrollerScrollable:dd}=t)})],["native-select",()=>import("./page-native-select-PHZVNLAL.js").then(t=>{({NativeSelectPreview:tA,DemoNativeSelectGroups:wd,DemoNativeSelectDisabled:vd,DemoNativeSelectInvalid:gd,DemoNativeSelectRtl:bd}=t)})],["navigation-menu",()=>import("./page-navigation-menu-SQH2YNCL.js").then(t=>{({NavigationMenuPreview:rA,DemoNavigationMenuRtl:xd}=t)})],["pagination",()=>import("./page-pagination-HNWQVCHF.js").then(t=>{({PaginationPreview:oA,DemoPaginationSimple:Cd,DemoPaginationIconsOnly:Sd,DemoPaginationRtl:Id}=t)})],["popover",()=>import("./page-popover-E3WO2HMV.js").then(t=>{({PopoverPreview:aA,DemoPopoverBasic:Ud,DemoPopoverAlignments:Ed,DemoPopoverForm:Dd,DemoPopoverRtl:Rd}=t)})],["progress",()=>import("./page-progress-2RXWAJ45.js").then(t=>{({ProgressPreview:sA,DemoProgressWithLabel:_d,DemoProgressControlled:Td,DemoProgressRtl:Pd}=t)})],["questionnaire",()=>import("./page-questionnaire-IZYQ5N7I.js").then(t=>{({QuestionnairePreview:lA,DemoQuestionnaireMultiple:Md,DemoQuestionnaireFreeform:Od,DemoQuestionnaireSkipExample:jd,DemoQuestionnaireShortcuts:zd,DemoQuestionnaireValidation:Hd,DemoQuestionnaireControlled:Gd,DemoQuestionnaireResume:Wd,DemoQuestionnaireConditional:Fd,DemoQuestionnaireNavigationState:qd,DemoQuestionnaireProgressExample:Nd,DemoQuestionnaireAnimated:Bd,DemoQuestionnaireCard:Ld,DemoQuestionnaireDialog:kd}=t)})],["radio-group",()=>import("./page-radio-group-W2P6S7KV.js").then(t=>{({RadioGroupPreview:cA,DemoRadioGroupDescription:Yd,DemoRadioGroupChoiceCard:Vd,DemoRadioGroupFieldset:Xd,DemoRadioGroupDisabled:Kd,DemoRadioGroupInvalid:$d,DemoRadioGroupRtl:Qd}=t)})],["resizable",()=>import("./page-resizable-34AYRB5G.js").then(t=>{({ResizablePreview:uA,DemoResizableVertical:e0,DemoResizableHandleDemo:Jd,DemoResizableRtl:Zd}=t)})],["scroll-area",()=>import("./page-scroll-area-RUSI72VC.js").then(t=>{({ScrollAreaPreview:fA,DemoScrollAreaHorizontalDemo:t0,DemoScrollAreaRtl:n0}=t)})],["select",()=>import("./page-select-7KBSSE54.js").then(t=>{({SelectPreview:mA,DemoSelectAlignItem:r0,DemoSelectGroups:o0,DemoSelectScrollable:l0,DemoSelectDisabled:i0,DemoSelectInvalid:a0,DemoSelectRtl:s0}=t)})],["separator",()=>import("./page-separator-5XL6RC3F.js").then(t=>{({SeparatorPreview:pA,DemoSeparatorVertical:m0,DemoSeparatorMenu:u0,DemoSeparatorList:c0,DemoSeparatorRtl:f0}=t)})],["sheet",()=>import("./page-sheet-MZQIFUBD.js").then(t=>{({SheetPreview:hA,DemoSheetSide:d0,DemoSheetNoCloseButton:p0,DemoSheetRtl:h0}=t)})],["sidebar",()=>import("./page-sidebar-DUJYTSKV.js").then(t=>{({SidebarPreview:dA}=t)})],["skeleton",()=>import("./page-skeleton-ICGVLLBT.js").then(t=>{({SkeletonPreview:yA,DemoSkeletonAvatar:y0,DemoSkeletonCard:A0,DemoSkeletonText:b0,DemoSkeletonForm:v0,DemoSkeletonTable:g0,DemoSkeletonRtl:w0}=t)})],["slider",()=>import("./page-slider-LUMVA2CS.js").then(t=>{({SliderPreview:AA,DemoSliderRange:C0,DemoSliderMultiple:I0,DemoSliderVertical:U0,DemoSliderControlled:x0,DemoSliderDisabled:S0,DemoSliderRtl:E0}=t)})],["sonner",()=>import("./page-sonner-THELI2AY.js").then(t=>{({SonnerPreview:vA,DemoSonnerTypes:T0,DemoSonnerDescription:D0,DemoSonnerPosition:R0}=t)})],["spinner",()=>import("./page-spinner-H5ALTPMD.js").then(t=>{({SpinnerPreview:wA,DemoSpinnerCustom:B0,DemoSpinnerSize:k0,DemoSpinnerButton:_0,DemoSpinnerBadge:P0,DemoSpinnerInputGroup:F0,DemoSpinnerEmpty:L0,DemoSpinnerRtl:G0}=t)})],["switch",()=>import("./page-switch-YKOYLV7U.js").then(t=>{({SwitchPreview:gA,DemoSwitchDescription:M0,DemoSwitchChoiceCard:O0,DemoSwitchDisabled:q0,DemoSwitchInvalid:N0,DemoSwitchSizes:z0,DemoSwitchRtl:W0}=t)})],["table",()=>import("./page-table-SM5WCQ4N.js").then(t=>{({TablePreview:bA,DemoTableFooterExample:H0,DemoTableActions:j0,DemoTableRtl:V0}=t)})],["tabs",()=>import("./page-tabs-AAXAVRLK.js").then(t=>{({TabsPreview:xA,DemoTabsLine:X0,DemoTabsVertical:Q0,DemoTabsDisabled:Y0,DemoTabsIcons:K0,DemoTabsRtl:$0}=t)})],["textarea",()=>import("./page-textarea-FJ7DVQI7.js").then(t=>{({TextareaPreview:SA,DemoTextareaField:ey,DemoTextareaDisabled:Z0,DemoTextareaInvalid:ty,DemoTextareaButton:J0,DemoTextareaRtl:ny}=t)})],["toast",()=>import("./page-toast-WITRDIGN.js").then(t=>{({ToastPreview:IA}=t)})],["toggle",()=>import("./page-toggle-WG724CII.js").then(t=>{({TogglePreview:EA,DemoToggleOutline:fy,DemoToggleText:hy,DemoToggleSizes:py,DemoToggleDisabled:ry,DemoToggleRtl:my}=t)})],["toggle-group",()=>import("./page-toggle-group-M7GTFOKZ.js").then(t=>{({ToggleGroupPreview:CA,DemoToggleGroupOutline:ay,DemoToggleGroupSizes:ly,DemoToggleGroupSpacing:cy,DemoToggleGroupVertical:uy,DemoToggleGroupDisabled:iy,DemoToggleGroupFontWeightSelector:oy,DemoToggleGroupRtl:sy}=t)})],["tooltip",()=>import("./page-tooltip-7P23CLGO.js").then(t=>{({TooltipPreview:UA,DemoTooltipSides:vy,DemoTooltipKeyboard:yy,DemoTooltipDisabled:dy,DemoTooltipRtl:Ay}=t)})],["trace",()=>import("./page-trace-AMVT3AT2.js").then(t=>{({TracePreview:DA,DemoTraceStatic:Dy,DemoTraceStatus:Ry,DemoTraceDescriptionDemo:by,DemoTraceCollapsibleDemo:wy,DemoTraceOpen:Cy,DemoTraceLink:Iy,DemoTraceDialog:xy,DemoTraceSheet:Ey,DemoTraceGroupDemo:Sy,DemoTraceSources:Uy,DemoTraceSteps:Ty,DemoTraceCommit:gy,DemoTraceTurn:By,DemoTraceThinking:Py,DemoTraceToolCalls:_y}=t)})],["typography",()=>import("./page-typography-NNRPYU3H.js").then(t=>{({TypographyExample:RA}=t)})],["ai-artifact",()=>import("./page-ai-artifact-K6BYXTX7.js").then(t=>{({AiArtifactPreview:_l}=t)})],["ai-chain-of-thought",()=>import("./page-ai-chain-of-thought-F4NLDVAH.js").then(t=>{({AiChainofThoughtPreview:Bl}=t)})],["ai-chat",()=>import("./page-ai-chat-RXMONNMF.js").then(t=>{({AiChatPreview:Ll}=t)})],["ai-checkpoint",()=>import("./page-ai-checkpoint-2MS6VR42.js").then(t=>{({AiCheckpointPreview:Fl}=t)})],["ai-confirmation",()=>import("./page-ai-confirmation-6GGW5B7E.js").then(t=>{({AiConfirmationPreview:Za}=t)})],["ai-context",()=>import("./page-ai-context-JRSUGU4X.js").then(t=>{({AiContextPreview:Gl}=t)})],["ai-file-tree",()=>import("./page-ai-file-tree-DMG6BUPI.js").then(t=>{({AiFileTreePreview:Ol}=t)})],["ai-inline-citation",()=>import("./page-ai-inline-citation-3EWVLPPW.js").then(t=>{({AiInlineCitationPreview:Ml}=t)})],["ai-message",()=>import("./page-ai-message-CYBHJ4QN.js").then(t=>{({AiMessagePreview:Nl}=t)})],["ai-message-actions",()=>import("./page-ai-message-actions-IIJAR4G6.js").then(t=>{({AiMessageActionsPreview:ql}=t)})],["ai-model-selector",()=>import("./page-ai-model-selector-JRJQSW2R.js").then(t=>{({AiModelSelectorPreview:Wl}=t)})],["ai-plan",()=>import("./page-ai-plan-4LZXALI3.js").then(t=>{({AiPlanPreview:zl,DemoAiPlanDetails:Mc}=t)})],["ai-prompt-input",()=>import("./page-ai-prompt-input-PLWT5NJD.js").then(t=>{({AiPromptInputPreview:jl}=t)})],["ai-queue",()=>import("./page-ai-queue-KKHSECKQ.js").then(t=>{({AiQueuePreview:Hl,DemoAiQueueDescriptions:qc}=t)})],["ai-reasoning",()=>import("./page-ai-reasoning-WLXM4YNO.js").then(t=>{({AiReasoningPreview:Vl,DemoAiReasoningDuration:Nc}=t)})],["ai-shimmer",()=>import("./page-ai-shimmer-V7KEG3FZ.js").then(t=>{({AiShimmerPreview:Yl}=t)})],["ai-sources",()=>import("./page-ai-sources-ENEYRGSG.js").then(t=>{({AiSourcesPreview:Kl}=t)})],["ai-stack-trace",()=>import("./page-ai-stack-trace-2RT4JTTI.js").then(t=>{({AiStackTracePreview:Xl,DemoAiStackTraceFrames:Wc}=t)})],["ai-subagent",()=>import("./page-ai-subagent-M27NZ7ZM.js").then(t=>{({AiSubagentPreview:$l,DemoAiSubagentRunning:jc,DemoAiSubagentDetails:zc}=t)})],["ai-suggestion",()=>import("./page-ai-suggestion-I377PLBJ.js").then(t=>{({AiSuggestionPreview:Ql}=t)})],["ai-task",()=>import("./page-ai-task-ZPS4S3AJ.js").then(t=>{({AiTaskPreview:Jl}=t)})],["ai-terminal",()=>import("./page-ai-terminal-LP6TBSEF.js").then(t=>{({AiTerminalPreview:Zl,DemoAiTerminalError:Hc}=t)})],["ai-test-results",()=>import("./page-ai-test-results-P2E57QUH.js").then(t=>{({AiTestResultsPreview:ec,DemoAiTestResultsSuites:Vc}=t)})],["ai-tool",()=>import("./page-ai-tool-L76GAGLX.js").then(t=>{({AiToolPreview:tc,DemoAiToolStates:Kc,DemoAiToolSheet:Yc,AiConfirmationPreview:Za}=t)})],["blocks-dashboard",()=>import("./page-blocks-dashboard-O7CREN25.js").then(t=>{({BlocksDashboardExample:uc}=t)})],["blocks-auth",()=>import("./page-blocks-auth-E7N3EG5P.js").then(t=>{({BlocksAuthExample:cc}=t)})],["charts-showcase",()=>import("./page-charts-showcase-57NFWJ7J.js").then(t=>{({ChartsShowcaseExample:xc}=t)})],["blocks-tasks-cards",()=>import("./page-blocks-tasks-cards-KX25N7WO.js").then(t=>{({BlocksTasksCardsExample:fc}=t)})],["buttons",()=>import("./page-buttons-RQ7OWG5W.js").then(t=>{({ButtonsExample:yc}=t)})],["cards",()=>import("./page-cards-5MHDQFL2.js").then(t=>{({CardsExample:wc}=t)})],["forms",()=>import("./page-forms-IDXVO5TK.js").then(t=>{({FormsExample:qy}=t)})],["overlays",()=>import("./page-overlays-SS5HBN6Y.js").then(t=>{({OverlaysExample:iA}=t)})],["navigation",()=>import("./page-navigation-VU2K5QAO.js").then(t=>{({NavigationExample:nA}=t)})],["data",()=>import("./page-data-QP6CIDEC.js").then(t=>{({DataExample:Tc}=t)})],["layout-panels",()=>import("./page-layout-panels-CKDY2QII.js").then(t=>{({LayoutPanelsExample:$y}=t)})],["ai",()=>import("./page-ai-OI7EOCNR.js").then(t=>{({AiExample:kl}=t)})],["ai-workflows",()=>import("./page-ai-workflows-ARDM36V7.js").then(t=>{({AiWorkflowsExample:nc}=t)})],["tailwind",()=>import("./page-tailwind-3QXW6Z3W.js")],["glass",()=>import("./page-glass-X4OK77NA.js").then(t=>{({GlassExample:Ny}=t)})]]);var Lr,ts=new Set;function TA(t){if(Lr??=JSON.parse(document.getElementById("page-dependencies").textContent),!!Object.hasOwn(Lr.pages,t))for(let e of Lr.pages[t]){if(ts.has(e))continue;ts.add(e);let n=document.createElement("link");n.rel="modulepreload",n.href=new URL(Lr.files[e],import.meta.url),document.head.append(n)}}var Zi=new Map;function ns(){if(Br.size===0)return"ready";let t=Pa.get_Current()?.get_Lifetime()?.get_MainView()?.get_ActivePageId(),e=Br.get(t);if(!e)return"ready";let n=Zi.get(t);if(n){if(Object.hasOwn(n,"error"))return PA(t,n.error),"failed"}else{let r={};Zi.set(t,r),e().then(()=>{Br.delete(t),Zi.delete(t)},i=>{r.error=i}),TA(t)}return"loading"}function PA(t,e){if(!document.getElementById("page-load-error")){console.error("Failed to load "+t,e);let n=document.createElement("dialog");n.id="page-load-error",n.setAttribute("role","alertdialog"),n.setAttribute("aria-label","Page unavailable");let r=document.createElement("button");r.textContent="Reload",r.addEventListener("click",()=>location.reload()),n.append("Could not load this page. Check your connection and try again. ",r),n.addEventListener("cancel",i=>i.preventDefault()),document.body.append(n),n.showModal()}}var eo=0,_A=1,rs=2,is=3,BA=4,LA=5,FA=0,os=1,GA=2,kA=0,OA=1,to=2,MA=3,qA=1,NA=2,WA=4,zA=8,jA=-1,HA=-2,VA=1,YA=2,as=3,ss=4,Nr="",lo=`
`,qg=16*1024*1024,ls=1,kr=0,KA=1,Or=2,As=3,XA=4,$A=5;var ro=7,io=8;var QA=1,cs=2,k=null,ne=new Map,vs=globalThis.__awauiCanvases??(globalThis.__awauiCanvases=new Map);var us=!1,Fr=null,no=null,vn=new Map,Mr=0;var oo=!1,dn=null,St=null;async function co(){k=await import("./callbacks-N4A2G7HK.js"),St=new AbortController,dn=new MessageChannel,dn.port1.onmessage=()=>{oo=!1,k.Drain()},dn.port1.unref?.(),dn.port2.unref?.(),JA()}function ao(){try{return typeof document.hasFocus=="function"?!!document.hasFocus():!0}catch{return!0}}function JA(){if(typeof document>"u")return;let t={signal:St.signal},e=r=>{for(let i of ne.values())k.OnActivation(i.handle,r)},n=r=>{for(let i of ne.values())k.OnLifecycle(i.handle,r)};typeof globalThis.addEventListener=="function"&&(globalThis.addEventListener("focus",()=>{e(!0),n(VA)},t),globalThis.addEventListener("blur",()=>{e(!1),n(YA)},t),globalThis.addEventListener("pagehide",()=>{e(!1),n(as)},t),globalThis.addEventListener("pageshow",()=>{e(ao()),n(ss)},t)),document.addEventListener("visibilitychange",()=>{let r=document.visibilityState!=="hidden";for(let i of ne.values())Ls(i);e(r&&ao()),n(r?ss:as)},t),document.addEventListener("fullscreenchange",()=>{let r=!!document.fullscreenElement;for(let i of ne.values())k.OnFullscreen(i.handle,r)},t)}function uo(){oo||!dn||(oo=!0,dn.port2.postMessage(0))}function ws(){return performance.now()}var Ht=t=>(t.shiftKey?1:0)|(t.ctrlKey?2:0)|(t.altKey?4:0)|(t.metaKey?8:0)|(typeof t.getModifierState=="function"&&t.getModifierState("AltGraph")?16:0),ZA=t=>t==="touch"?1:t==="pen"?2:0;function gs(t,e,n,r){let i=document.getElementById(e);if(!i||String(i.tagName).toUpperCase()!=="CANVAS")return null;for(let p of ne.values())if(p.canvas===i)return Float64Array.of(jA);let o=null;if(!((r&zA)!==0)){try{o=i.getContext("2d",{alpha:!!n})}catch{}if(!o)return Float64Array.of(HA)}let l=o&&typeof o.getContextAttributes=="function"?o.getContextAttributes().alpha!==!1:!!n,c=new AbortController,f=c.signal,u={handle:t,canvas:i,ctx:o,abort:c,input:null,raf:0,image:null,imageBuffer:null,imagePtr:0,cssWidth:0,cssHeight:0,dpr:globalThis.devicePixelRatio||1,deviceWidth:NaN,deviceHeight:NaN,pageVisible:document.visibilityState!=="hidden",intersecting:!0,visible:!0,composing:!1,resetting:!1,afterReset:!1,caret:{x:0,y:0,w:1,h:16},textInput:{enabled:!1,mode:"text",lang:null,enterKeyHint:null},resizeObserver:null,intersectionObserver:null,dprQuery:null,a11y:null,nativeOverlay:null};ne.set(t,u),vs.set(t,i),i.style.touchAction="none",i.style.userSelect="none",i.style.webkitUserSelect="none",i.style.webkitTapHighlightColor="transparent",i.style.outline="none",u.input=av(u,f),yo(u),tv(u,r,f),ov(u,f),ev(u),r&WA&&typeof IntersectionObserver=="function"&&(u.intersectionObserver=new IntersectionObserver(p=>{let d=p[p.length-1];u.intersecting=!!d.isIntersecting,Ls(u)}),u.intersectionObserver.observe(i)),r&qA&&i.addEventListener("contextmenu",p=>p.preventDefault(),{signal:f});let m=i.getBoundingClientRect();return u.rect={left:m.left,top:m.top,width:m.width,height:m.height},u.cssWidth=m.width,u.cssHeight=m.height,u.visible=u.pageVisible,Float64Array.of(u.cssWidth,u.cssHeight,u.dpr,NaN,NaN,l?1:0,u.visible?1:0)}function bs(t,e){let n=ne.get(t);n&&(ne.delete(t),vs.delete(t),zs(n),hv(n),n.raf&&cancelAnimationFrame(n.raf),n.abort.abort(),n.resizeObserver?.disconnect(),n.intersectionObserver?.disconnect(),n.dprQuery?.removeEventListener("change",n.dprListener),n.input.remove(),n.image=null,e&&n.canvas.remove())}function Wr(t){let e=ne.get(t);!e||e.raf||(e.raf=requestAnimationFrame(n=>{e.raf=0;let r=ns();if(r==="loading")return Wr(t);if(r!=="failed"){e.inFrame=!0;try{k.OnFrame(t,n)}finally{e.inFrame=!1,e.inputRect=null}}}))}function fo(t){let e=ne.get(t);!e||!e.raf||(cancelAnimationFrame(e.raf),e.raf=0)}function xs(t,e,n,r){let i=ne.get(t);if(!i||!i.ctx)return 0;let o=performance.now();if(!(e instanceof Uint8Array)||e.length<n*r*4)throw new RangeError("Invalid RGBA frame");let{buffer:a,byteOffset:l}=e;(i.image===null||i.imageBuffer!==a||i.imagePtr!==l||i.image.width!==n||i.image.height!==r)&&(i.image=new ImageData(new Uint8ClampedArray(a,l,n*r*4),n,r),i.imageBuffer=a,i.imagePtr=l);let c=i.canvas;return c.width!==n&&(c.width=n),c.height!==r&&(c.height=r),i.ctx.putImageData(i.image,0,0),performance.now()-o}function Ss(t,e){let n=ne.get(t);n&&(n.canvas.style.cursor=e)}function Is(t,e){let n=ne.get(t);if(!n)return!1;if(n.ctx)return!0;try{n.ctx=n.canvas.getContext("2d",{alpha:!!e})}catch{n.ctx=null}return!!n.ctx}function Cs(){return ao()}function Es(){try{return!!document.fullscreenElement}catch{return!1}}function Us(t){if(!ne.has(t)||typeof document.createElement!="function")return new Float64Array(4);let e=null;try{e=document.createElement("div");let n=e.style;n.position="fixed",n.left="0",n.top="0",n.width="0",n.height="0",n.visibility="hidden",n.pointerEvents="none",n.paddingTop="env(safe-area-inset-top)",n.paddingRight="env(safe-area-inset-right)",n.paddingBottom="env(safe-area-inset-bottom)",n.paddingLeft="env(safe-area-inset-left)",document.body.appendChild(e);let r=getComputedStyle(e),i=o=>{let a=parseFloat(r[o]);return Number.isFinite(a)?Math.max(0,a):0};return Float64Array.of(i("paddingLeft"),i("paddingTop"),i("paddingRight"),i("paddingBottom"))}catch{return new Float64Array(4)}finally{e&&e.remove()}}function Ds(){try{let t=globalThis.screen;if(!t)return"";let e=Number(t.width)||0,n=Number(t.height)||0,r=Number(t.availWidth)||e,i=Number(t.availHeight)||n,o=Number.isFinite(t.availLeft)?t.availLeft:0,a=Number.isFinite(t.availTop)?t.availTop:0,l=Number(globalThis.devicePixelRatio)||1;return[t.orientation&&t.orientation.type?String(t.orientation.type):"",e,n,r,i,o,a,l].join("|")}catch{return""}}function Rs(){if(us||typeof document>"u")return;us=!0;let t=()=>{k.OnScreensChanged()};if(typeof globalThis.addEventListener=="function"&&(globalThis.addEventListener("resize",t,{signal:St?.signal}),globalThis.addEventListener("orientationchange",t,{signal:St?.signal})),typeof globalThis.matchMedia=="function"){let e=()=>{Fr&&Fr.removeEventListener("change",no);let n=Number(globalThis.devicePixelRatio)||1;Fr=globalThis.matchMedia(`(resolution: ${n}dppx)`),no=()=>{t(),e()},Fr.addEventListener("change",no,{signal:St?.signal})};e()}}var fs=null,et=null;function tt(t){try{return typeof globalThis.matchMedia=="function"?globalThis.matchMedia(t):null}catch{return null}}function yn(t,e){t&&typeof t.addEventListener=="function"&&t.addEventListener("change",e,{signal:St?.signal})}function Ts(){let t=tt("(prefers-color-scheme: dark)"),e=tt("(prefers-reduced-motion: reduce)");return fs||(fs={dark:t,reduced:e},yn(t,()=>{try{k.OnPreference(0,!!t.matches)}catch{}}),yn(e,()=>{try{k.OnPreference(1,!!e.matches)}catch{}})),Float64Array.of(t&&t.matches?1:0,e&&e.matches?1:0)}function Ps(){let t=et?et.forced:tt("(forced-colors: active)"),e=et?et.contrast:tt("(prefers-contrast: more)"),n=et?et.pointer:tt("(pointer: coarse)"),r=et?et.anyPointer:tt("(any-pointer: coarse)"),i=!!(t&&t.matches||e&&e.matches),o=!!(n&&n.matches),a=!!(r&&r.matches),l=!1,c="";try{let f=globalThis.CSS;if(f&&typeof f.supports=="function"&&f.supports("color","AccentColor")&&typeof globalThis.getComputedStyle=="function"&&typeof document.createElement=="function"){let u=document.createElement("div");u.style.color="AccentColor",u.style.display="none",document.body.appendChild(u);try{c=globalThis.getComputedStyle(u).color||""}finally{u.remove()}l=c.length>0}}catch{l=!1,c=""}return`${i?1:0}|${l?1:0}|${c}|${o?1:0}|${a?1:0}`}function _s(){return Ps()}function Bs(){if(!et){let t=tt("(forced-colors: active)"),e=tt("(prefers-contrast: more)"),n=tt("(pointer: coarse)"),r=tt("(any-pointer: coarse)");et={forced:t,contrast:e,pointer:n,anyPointer:r};let i=()=>{try{k.OnPlatformSettingsChanged()}catch{}};yn(t,i),yn(e,i),yn(n,i),yn(r,i)}return Ps()}function Wn(t){let e=t.canvas.getBoundingClientRect();return t.rect={left:e.left,top:e.top,width:e.width,height:e.height},t.rect}function ev(t){let e=()=>k.OnResize(t.handle,t.cssWidth,t.cssHeight,t.dpr,t.deviceWidth,t.deviceHeight);if(typeof ResizeObserver=="function"){t.resizeObserver=new ResizeObserver(r=>{let i=r[r.length-1],o=i.contentBoxSize&&i.contentBoxSize[0];t.cssWidth=o?o.inlineSize:i.contentRect.width,t.cssHeight=o?o.blockSize:i.contentRect.height;let a=i.devicePixelContentBoxSize&&i.devicePixelContentBoxSize[0];t.deviceWidth=a?a.inlineSize:NaN,t.deviceHeight=a?a.blockSize:NaN,t.dpr=globalThis.devicePixelRatio||1;let l=Wn(t);e(),Ao(t,l)});try{t.resizeObserver.observe(t.canvas,{box:"device-pixel-content-box"})}catch{t.resizeObserver.observe(t.canvas,{box:"content-box"})}}let n=()=>{typeof matchMedia=="function"&&(t.dprQuery?.removeEventListener("change",t.dprListener),t.dprQuery=matchMedia(`(resolution: ${globalThis.devicePixelRatio||1}dppx)`),t.dprListener=()=>{ne.has(t.handle)&&(t.dpr=globalThis.devicePixelRatio||1,t.deviceWidth=NaN,t.deviceHeight=NaN,e(),n())},t.dprQuery.addEventListener("change",t.dprListener))};n(),typeof navigator<"u"&&navigator.windowControlsOverlay&&typeof navigator.windowControlsOverlay.addEventListener=="function"&&navigator.windowControlsOverlay.addEventListener("geometrychange",()=>{ne.has(t.handle)&&e()},{signal:t.abort.signal})}function Ls(t){t.pageVisible=document.visibilityState!=="hidden";let e=t.pageVisible&&t.intersecting;e!==t.visible&&(t.visible=e,k.OnVisibility(t.handle,e))}function tv(t,e,n){let r=t.canvas,i=(e&NA)!==0,o=(_,O,Q)=>k.OnPointer(t.handle,O,ZA(_.pointerType),_.pointerId,_.clientX-Q.left,_.clientY-Q.top,Q.width,Q.height,_.button,_.buttons,_.pressure,Ht(_),_.timeStamp),a=()=>{t.rect=null};typeof globalThis.addEventListener=="function"&&(globalThis.addEventListener("resize",a,{passive:!0,signal:n}),globalThis.addEventListener("scroll",a,{capture:!0,passive:!0,signal:n}));let l=(_,O)=>r.addEventListener(_,Q=>{let Le=O===eo||O===is||!t.rect?Wn(t):t.rect;if(O===eo){try{r.setPointerCapture(Q.pointerId)}catch{}Q.preventDefault(),Gs(t)}if(O===rs&&i&&Q.button===-1&&typeof Q.getCoalescedEvents=="function"){let it=Q.getCoalescedEvents();if(it.length>0){for(let ot of it)o(ot,O,Le);return}}o(Q,O,Le)},{signal:n});l("pointerdown",eo),l("pointerup",_A),l("pointermove",rs),l("pointerenter",is),l("pointerleave",BA),l("pointercancel",LA);let c=!1,f=1,u=0,m=!1,p=!1,d=1,y=0,S=0,E=0,j=0,P=()=>{if(y=0,!p)return;p=!1;let _=t.rect||Wn(t);typeof k.OnGesture=="function"&&k.OnGesture(t.handle,0,3,S,E,_.width,_.height,d,0,0,0,j,performance.now()),d=1},T=(_,O)=>{O.preventDefault();let Q=t.rect||Wn(t),Le=(typeof O.clientX=="number"?O.clientX:Q.left)-Q.left,it=(typeof O.clientY=="number"?O.clientY:Q.top)-Q.top,ot=typeof O.scale=="number"&&Number.isFinite(O.scale)&&O.scale>0?O.scale:1,Rt=typeof O.rotation=="number"&&Number.isFinite(O.rotation)?O.rotation:0,ht=Ht(O);_===1&&(c=!0,f=1,u=0,m=!1);let mi=ot-f,Co=Rt-u;if(f=ot,u=Rt,typeof k.OnGesture=="function"&&(k.OnGesture(t.handle,0,_,Le,it,Q.width,Q.height,ot,mi,0,0,ht,O.timeStamp),m||Math.abs(Co)>.001)){let il=_===3?3:m?2:1;m=!0,k.OnGesture(t.handle,1,il,Le,it,Q.width,Q.height,1,0,Rt,Co,ht,O.timeStamp)}_===3&&(c=!1,m=!1)};r.addEventListener("gesturestart",_=>T(1,_),{passive:!1,signal:n}),r.addEventListener("gesturechange",_=>T(2,_),{passive:!1,signal:n}),r.addEventListener("gestureend",_=>T(3,_),{passive:!1,signal:n}),r.addEventListener("wheel",_=>{_.preventDefault();let O=t.rect||Wn(t),Q=_.clientX-O.left,Le=_.clientY-O.top;if(_.ctrlKey&&_.deltaMode===0&&!c&&typeof k.OnGesture=="function"){let ot=p?2:1;p||(p=!0,d=1);let Rt=Math.exp(-Math.max(-100,Math.min(100,_.deltaY))*.01),ht=Math.max(.001,Math.min(1e3,d*Rt)),mi=ht-d;d=ht,S=Q,E=Le,j=Ht(_),k.OnGesture(t.handle,0,ot,Q,Le,O.width,O.height,ht,mi,0,0,j,_.timeStamp),y&&clearTimeout(y),y=setTimeout(P,150);return}let it=typeof _.wheelDeltaY=="number"?_.wheelDeltaY:NaN;k.OnWheel(t.handle,Q,Le,O.width,O.height,_.deltaX,_.deltaY,_.deltaMode,it,_.buttons,Ht(_),_.timeStamp)},{passive:!1,signal:n}),n.addEventListener("abort",()=>{y&&(clearTimeout(y),y=0)})}var nv=new Set(["text/plain","text/html","text/uri-list","Files"]);function Fs(t){let e=typeof t.size=="number"?t.size:-1,n=t.type||"",r=t.name||"file",i=++Mr;return vn.set(i,{kind:"r",file:t,name:r,size:e,type:n,writable:!1}),qr(i,r,e,n,!1)}function mo(t){let e=[];if(!t)return"";for(let n=0;n<t.length;n++){let r=t[n];r&&e.push(Fs(r))}return e.join(lo)}function ms(t){let e=++Mr,n=t.name;if(t.isDirectory)return vn.set(e,{kind:"directory",handle:t,name:n}),[e,encodeURIComponent(n),-1,"","directory"].join(Nr);let r={getFile:()=>new Promise((i,o)=>t.file(i,o))};return vn.set(e,{kind:"r",handle:r,name:n,size:-1,writable:!1}),qr(e,n,-1,"",!1)}function rv(t){let e=t&&t.items&&Array.from(t.items).filter(r=>r.kind==="file");if(!e||!e.length)return mo(t&&t.files);let n=[];for(let[r,i]of e.entries()){let o,a;try{o=(i.getAsEntry||i.webkitGetAsEntry)?.call(i)}catch{}if(o?.isDirectory){n.push(ms(o));continue}try{a=i.getAsFile?.()}catch{}a??=t.files?.[r],a?n.push(Fs(a)):o?.isFile&&n.push(ms(o))}return n.join(lo)}function iv(t){let e=i=>{try{return(t&&typeof t.getData=="function"?t.getData(i):"")||""}catch{return""}},n=t&&t.types?Array.from(t.types):[],r=[];for(let i of n){if(nv.has(i))continue;let o=e(i);o&&r.push(encodeURIComponent(i)+Nr+encodeURIComponent(o))}return{text:e("text/plain"),html:e("text/html"),uris:e("text/uri-list"),custom:r.join(lo),files:rv(t)}}function ov(t,e){let n=t.canvas,r=(o,a,l)=>{let c=a.dataTransfer,f=n.getBoundingClientRect(),u=c&&c.types?Array.from(c.types):[],m=c&&typeof c.effectAllowed=="string"?c.effectAllowed:"uninitialized",p=l?iv(c):{text:"",html:"",uris:"",custom:"",files:""},d=k.OnDrag(t.handle,o,a.clientX-f.left,a.clientY-f.top,m,Ht(a),u.join(Nr),p.text,p.html,p.uris,p.custom,p.files);return{effect:typeof d=="string"&&d.length>0?d:"none",dt:c}},i=(o,a,l)=>n.addEventListener(o,c=>{if(a===to){k.OnDrag(t.handle,to,0,0,"uninitialized",0,"","","","","","");return}let{effect:f,dt:u}=r(a,c,l);if(f!=="none"&&(c.preventDefault(),u))try{u.dropEffect=f}catch{}},{signal:e});i("dragenter",kA,!1),i("dragover",OA,!1),i("dragleave",to,!1),i("drop",MA,!0)}function av(t,e){let n=document.createElement("textarea");n.setAttribute("autocomplete","off"),n.setAttribute("autocorrect","off"),n.setAttribute("autocapitalize","off"),n.setAttribute("spellcheck","false"),n.setAttribute("aria-label",t.canvas.getAttribute("aria-label")||"AwAUI input"),n.setAttribute("inputmode","none"),n.tabIndex=-1;let r=n.style;r.position="fixed",r.left="0px",r.top="0px",r.width="1px",r.height="16px",r.padding="0",r.margin="0",r.border="0",r.outline="none",r.resize="none",r.overflow="hidden",r.whiteSpace="pre",r.opacity="0",r.color="transparent",r.background="transparent",r.caretColor="transparent",r.pointerEvents="none",r.fontSize="16px",r.zIndex="-1",document.body.appendChild(n);let i=t.handle,o=()=>{!t.composing&&n.value!==""&&(n.value="")},a=c=>f=>{let u=f.isComposing||f.keyCode===229;k.OnKey(i,c,f.code||"",f.key||"",f.keyCode|0,Ht(f),!!f.repeat,u,f.timeStamp)&&f.preventDefault()};n.addEventListener("keydown",a(!0),{signal:e}),n.addEventListener("keyup",a(!1),{signal:e}),n.addEventListener("beforeinput",c=>{if(t.resetting)return;let f=c.data??(c.dataTransfer?c.dataTransfer.getData("text/plain"):null);k.OnBeforeInput(i,c.inputType||"",f,!!c.isComposing||t.composing)&&c.preventDefault()},{signal:e}),n.addEventListener("input",c=>{if(t.resetting)return;if(t.composing||c.isComposing){k.OnComposition(i,os,n.value,n.selectionStart|0,n.selectionEnd|0);return}if((c.inputType||"").includes("Composition")){o();return}if(n.value!==""){let u=n.value;n.value="",k.OnTextInput(i,u)}},{signal:e}),n.addEventListener("compositionstart",c=>{t.resetting||(t.afterReset=!1,o(),t.composing=!0,k.OnComposition(i,FA,c.data||"",-1,-1))},{signal:e}),n.addEventListener("compositionupdate",c=>{t.resetting||(t.composing=!0,k.OnComposition(i,os,c.data||"",n.selectionStart|0,n.selectionEnd|0))},{signal:e}),n.addEventListener("compositionend",c=>{t.resetting||t.afterReset&&!t.composing||(t.composing=!1,k.OnComposition(i,GA,c.data||"",-1,-1),setTimeout(o,0))},{signal:e}),n.addEventListener("focus",()=>{Ao(t),t.resetting||k.OnFocus(i,!0)},{signal:e}),n.addEventListener("blur",()=>{t.resetting||k.OnFocus(i,!1)},{signal:e}),n.addEventListener("paste",c=>{c.preventDefault();let f=c.clipboardData;if(!f)return;let u=f.getData("text/plain")||"",m=mo(f.files);(u||m)&&k.OnPaste(i,u,m)},{signal:e});let l=c=>f=>{let u=k.OnCopy(i,c);u==null||!f.clipboardData||(f.clipboardData.setData("text/plain",u),f.preventDefault())};return n.addEventListener("copy",l(!1),{signal:e}),n.addEventListener("cut",l(!0),{signal:e}),n}function Gs(t){document.activeElement!==t.input&&t.input.focus({preventScroll:!0})}function ks(t){let e=ne.get(t);e&&Gs(e)}function Os(t){let e=ne.get(t);if(e){e.resetting=!0;try{let n=document.activeElement===e.input;e.composing=!1,n&&e.input.blur(),e.input.value="",n&&e.input.focus({preventScroll:!0})}finally{e.resetting=!1}e.afterReset=!0,setTimeout(()=>{e.afterReset=!1},0)}}function po(t,e){let n=ne.get(t);n&&(n.textInput.enabled=!!e,yo(n))}function ho(t,e,n,r){let i=ne.get(t);i&&(i.textInput.lang=e||null,i.textInput.mode=n||"text",i.textInput.enterKeyHint=r||null,yo(i))}function yo(t){let e=t.input,n=t.textInput;e.setAttribute("inputmode",n.enabled?n.mode:"none"),n.lang?e.setAttribute("lang",n.lang):e.removeAttribute("lang"),n.enterKeyHint?e.setAttribute("enterkeyhint",n.enterKeyHint):e.removeAttribute("enterkeyhint")}function Ms(t,e,n,r,i){let o=ne.get(t);o&&(o.caret={x:e,y:n,w:r,h:i},Ao(o))}function Ao(t,e=t.inputRect||t.canvas.getBoundingClientRect()){let n=t.cssWidth>0?e.width/t.cssWidth:1,r=t.cssHeight>0?e.height/t.cssHeight:1,i=t.caret,o=t.input.style;o.left=`${e.left+i.x*n}px`,o.top=`${e.top+i.y*r}px`,o.height=`${Math.max(1,i.h*r)}px`}function sv(){try{if(globalThis.AWAUI_BROWSER_A11Y===0||globalThis.AWAUI_BROWSER_A11Y==="0")return!0;let t=globalThis.process&&globalThis.process.env;if(t&&t.AWAUI_BROWSER_A11Y==="0")return!0}catch{}return!1}function lv(t){let e="";for(let n=0;n<t.length;n++){let r=t.charCodeAt(n);if(r>=55296&&r<=56319){let i=n+1<t.length?t.charCodeAt(n+1):0;if(i>=56320&&i<=57343){e+=t[n]+t[n+1],n++;continue}e+="�"}else r>=56320&&r<=57343?e+="�":e+=t[n]}return encodeURIComponent(e)}function so(t,e){return"awaui-a11y-"+t+"-"+lv(String(e))}function B(t,e,n){if(n==null||n===""){t.getAttribute(e)!=null&&t.removeAttribute(e);return}let r=String(n);t.getAttribute(e)!==r&&t.setAttribute(e,r)}function An(t,e){(t.textContent??"")!==e&&(t.textContent=e)}function Gr(t,e){let n=Number(t);return Number.isFinite(n)?Math.max(e??-1e7,Math.min(1e7,n)):0}function ps(t,e){for(let n=e;n;n=n.parentNode)if(n===t)return!0;return!1}function qs(t){let e=ne.get(t);if(!e||sv()||typeof document>"u"||!document.body)return!1;if(e.a11y)return!0;let n=document.createElement("div");n.setAttribute("data-awaui-a11y",String(t));let r=n.style;r.position="absolute",r.opacity="0",r.pointerEvents="none",r.overflow="hidden",r.contain="layout style",r.zIndex="2147483647",r.margin="0",r.padding="0",r.border="0",document.body.appendChild(n);let i=new AbortController,o={container:n,abort:i,nodes:new Map,focusedId:null,internalFocus:!1,structure:null,resizeObserver:null};e.a11y=o;let a=()=>{try{let l=e.canvas.getBoundingClientRect(),c=Number(globalThis.scrollX??globalThis.pageXOffset??0)||0,f=Number(globalThis.scrollY??globalThis.pageYOffset??0)||0;r.left=`${l.left+c}px`,r.top=`${l.top+f}px`,r.width=`${Math.max(0,l.width)}px`,r.height=`${Math.max(0,l.height)}px`}catch{}};if(o.reposition=a,a(),typeof globalThis.addEventListener=="function"?(globalThis.addEventListener("scroll",a,{capture:!0,passive:!0,signal:i.signal}),globalThis.addEventListener("resize",a,{passive:!0,signal:i.signal})):typeof document.addEventListener=="function"&&document.addEventListener("scroll",a,{capture:!0,passive:!0,signal:i.signal}),typeof ResizeObserver=="function")try{o.resizeObserver=new ResizeObserver(a),o.resizeObserver.observe(e.canvas)}catch{o.resizeObserver=null}return!0}function Ns(t,e){let n=ne.get(t);if(!n||!n.a11y)return!1;let r;try{r=JSON.parse(e)}catch{return!1}if(!r||typeof r!="object"||r.v!=null&&r.v!==ls)return!1;if(n.inFrame&&n.textInput.enabled&&!n.inputRect&&(n.inputRect=n.canvas.getBoundingClientRect()),r.bounds!=null||r.edits!=null||r.moves!=null){let i=n.a11y,o=r.edits==null?r.bounds:r.moves;if(r.v!==ls||r.n!=null||!Array.isArray(o)||o.length>i.nodes.size||r.bounds!=null&&(r.moves!=null||r.edits!=null))return!1;if(r.edits!=null){if(!Array.isArray(r.edits)||r.edits.length>i.nodes.size)return!1;for(let a of r.edits){if(!Array.isArray(a)||a.length!==5||!i.nodes.has(a[0])||typeof a[4]!="boolean")return!1;for(let c=1;c<=3;c++)if(a[c]!==null&&typeof a[c]!="string")return!1;let l=i.nodes.get(a[0]).__awauiNode;if(Array.isArray(l.st)&&l.st.includes("password"))return!1}}for(let a of o)if(!Array.isArray(a)||a.length!==2||!i.nodes.has(a[0])||!Array.isArray(a[1])||a[1].length!==4||!a[1].every(Number.isFinite))return!1;!n.rect&&typeof i.reposition=="function"&&i.reposition();for(let[a,l]of o){let c=i.nodes.get(a);Hs(c,l),c.__awauiNode.b=l,c.__awauiSig=null}if(r.edits!=null)for(let[a,l,c,f,u]of r.edits){let m=i.nodes.get(a),p=m.__awauiNode,d=Array.isArray(p.st)?p.st.filter(y=>y!=="selected"):[];u&&d.push("selected"),js(n,m,{...p,nm:l,d:c,v:f,st:d},!0),m.__awauiSig=null,a===i.focusedId&&n.input&&B(n.input,"aria-label",l||n.canvas.getAttribute("aria-label")||"AwAUI input")}return!0}return Array.isArray(r.n)?(fv(n,r),!0):!1}function Ws(t){let e=ne.get(t);e&&zs(e)}function zs(t){let e=t.a11y;if(e){if(t.a11y=null,e.abort.abort(),e.resizeObserver)try{e.resizeObserver.disconnect()}catch{}for(let n of e.nodes.values())try{n.remove()}catch{}e.nodes.clear();try{e.container.remove()}catch{}}}function cv(t,e){let n=document.createElement("div");n.__awauiId=e,n.setAttribute("id",so(t.handle,e)),n.setAttribute("data-awaui-id",e);let r=n.style;r.position="absolute",r.margin="0",r.padding="0",r.border="0",r.pointerEvents="none",r.overflow="visible",r.whiteSpace="nowrap";let i=t.a11y,o=i.abort.signal;return n.addEventListener("click",a=>{a&&typeof a.preventDefault=="function"&&a.preventDefault(),hs(t,n,[kr,Or,ro])},{signal:o}),n.addEventListener("keydown",a=>{let l=a&&a.key?a.key:"";if(l==="Tab"){typeof k.OnKey=="function"&&k.OnKey(t.handle,!0,a.code||"Tab","Tab",9,Ht(a),!!a.repeat,!1,a.timeStamp||0)&&a&&typeof a.preventDefault=="function"&&a.preventDefault();return}let c;if(l==="Enter")c=[kr,Or];else if(l===" "||l==="Spacebar")c=[Or,kr];else if(l==="ArrowUp")c=[XA];else if(l==="ArrowDown")c=[$A];else if(l==="ArrowRight")c=[ro];else if(l==="ArrowLeft")c=[io];else return;hs(t,n,c)&&a&&typeof a.preventDefault=="function"&&a.preventDefault()},{signal:o}),n.addEventListener("focus",()=>{i.internalFocus||typeof n.__awauiId=="string"&&k.OnA11yFocus(t.handle,n.__awauiId)},{signal:o}),n.addEventListener("input",()=>{i.internalFocus||n.getAttribute("contenteditable")==="true"&&typeof n.__awauiId=="string"&&k.OnA11yAction(t.handle,n.__awauiId,As,n.textContent??"")},{signal:o}),n}function hs(t,e,n){let r=e.__awauiActions;if(!Array.isArray(r))return!1;for(let i of n)if(r.indexOf(i)>=0)return k.OnA11yAction(t.handle,e.__awauiId,i,null),!0;return!1}function uv(t,e){if(t.__awauiLiveText===e)return;let n=t.__awauiLiveText===void 0;if(t.__awauiLiveText=e,n){An(t,e);return}An(t,"");let r=()=>{t.__awauiLiveText===e&&An(t,e)};typeof setTimeout=="function"?setTimeout(r,0):r()}function js(t,e,n,r=!1){let i=Array.isArray(n.a)?n.a.filter(T=>Number.isInteger(T)&&T>=kr&&T<=io):[];e.__awauiActions=i;let a=(Array.isArray(n.c)?n.c.filter(T=>typeof T=="string"&&T.length>0):[]).length===0,l=typeof n.nm=="string"?n.nm:null,c=typeof n.d=="string"?n.d:null,f=typeof n.v=="string"?n.v:null,u=new Set(Array.isArray(n.st)?n.st.filter(T=>typeof T=="string"):[]),m=typeof n.r=="string"&&n.r.length>0&&n.r.length<=64?n.r:"group",p=n.lv===QA?"polite":n.lv===cs?"assertive":null;p&&(m==="group"||m==="generic"||m==="application"||m==="paragraph")&&(m=n.lv===cs?"alert":"status"),B(e,"role",m);let d=u.has("password"),y=!d&&(m==="textbox"||m==="searchbox"||m==="spinbutton")&&i.indexOf(As)>=0;B(e,"contenteditable",y?"true":null),B(e,"spellcheck",y?"false":null),B(e,"aria-roledescription",d?"password":null),B(e,"aria-label",l),B(e,"aria-description",c),y?(B(e,"aria-valuetext",null),B(e,"aria-valuenow",null)):f!=null?(B(e,"aria-valuetext",f),B(e,"aria-valuenow",/^-?\d+(?:\.\d+)?$/.test(f)?f:null)):(B(e,"aria-valuetext",null),B(e,"aria-valuenow",null)),a&&!y&&!p&&An(e,l??f??""),a&&y&&An(e,f??""),a||B(e,"aria-label",l),p?(B(e,"aria-live",p),B(e,"aria-atomic","true"),a&&uv(e,l??f??"")):(B(e,"aria-live",null),B(e,"aria-atomic",null),e.__awauiLiveText=null);let S=i.indexOf(ro)>=0||i.indexOf(io)>=0,E=m==="checkbox"||m==="radio"||m==="switch"||m==="menuitemcheckbox"||m==="menuitemradio",j=!E&&i.indexOf(Or)>=0;B(e,"aria-disabled",u.has("disabled")?"true":null),B(e,"aria-checked",E?u.has("mixed")?"mixed":u.has("checked")?"true":"false":null),B(e,"aria-selected",u.has("selected")?"true":null),B(e,"aria-expanded",u.has("expanded")?"true":S?"false":null),B(e,"aria-pressed",j?u.has("pressed")?"true":"false":null),B(e,"aria-invalid",u.has("invalid")?"true":null),B(e,"aria-busy",u.has("busy")?"true":null),B(e,"aria-required",u.has("required")?"true":null),B(e,"aria-readonly",u.has("readonly")?"true":null),B(e,"aria-multiselectable",u.has("multiselectable")?"true":null),B(e,"aria-hidden",u.has("hidden")?"true":null),B(e,"data-awaui-focused",u.has("focused")?"true":null),Number.isInteger(n.lvl)?B(e,"aria-level",String(n.lvl)):B(e,"aria-level",null),B(e,"aria-posinset",Number.isInteger(n.ps)?String(n.ps):null),B(e,"aria-setsize",Number.isInteger(n.ss)?String(n.ss):null),B(e,"aria-haspopup",typeof n.hp=="string"?n.hp:null),B(e,"aria-modal",n.md===1?"true":null),B(e,"aria-keyshortcuts",typeof n.ks=="string"?n.ks:null);let P=T=>{let _=Array.isArray(n[T])?n[T].filter(O=>typeof O=="string"&&O.length>0):[];return _.length>0?_.map(O=>so(t.handle,O)).join(" "):null};B(e,"aria-labelledby",P("lb")),B(e,"aria-controls",P("ct")),B(e,"aria-describedby",P("db")),B(e,"aria-activedescendant",typeof n.ad=="string"&&n.ad.length>0?so(t.handle,n.ad):null),e.__awauiFocusable=(y||d||i.indexOf(KA)>=0)&&!u.has("disabled")&&!u.has("hidden"),e.__awauiName=l,r||B(e,"tabindex",e.__awauiFocusable?"-1":null),Hs(e,Array.isArray(n.b)?n.b:[0,0,0,0]),e.__awauiNode=n}function Hs(t,e){let n=Gr(e[0]),r=Gr(e[1]),i=Gr(e[2],0),o=Gr(e[3],0);t.__awauiBx!==n&&(t.style.left=`${n}px`,t.__awauiBx=n),t.__awauiBy!==r&&(t.style.top=`${r}px`,t.__awauiBy=r),t.__awauiBw!==i&&(t.style.width=`${i}px`,t.__awauiBw=i),t.__awauiBh!==o&&(t.style.height=`${o}px`,t.__awauiBh=o)}function fv(t,e){let n=t.a11y;if(!n)return;!t.rect&&typeof n.reposition=="function"&&n.reposition();let r=[],i=new Set;for(let d of e.n){if(!d||typeof d!="object")continue;let y=d.i;typeof y!="string"||y.length===0||y.length>4096||i.has(y)||(i.add(y),r.push(d))}for(let[d,y]of n.nodes)if(!i.has(d)){n.nodes.delete(d);try{y.remove()}catch{}}for(let d of r){let y=n.nodes.get(d.i),S=!1;y||(y=cv(t,d.i),n.nodes.set(d.i,y),S=!0);let E=JSON.stringify(d);(S||y.__awauiSig!==E)&&(js(t,y,d),y.__awauiSig=E)}let o=new Map;for(let d of r)if(Array.isArray(d.c))for(let y of d.c)typeof y=="string"&&i.has(y)&&!o.has(y)&&o.set(y,d.i);let a=r.map(d=>d.i+"|"+(Array.isArray(d.c)?d.c.join(","):"")).join(";"),l=a!==n.structure,c=ps(n.container,document.activeElement);if(l){for(let d of r)if(Array.isArray(d.c)&&d.c.length>0){let y=n.nodes.get(d.i);y&&An(y,"")}}for(let d of r){let y=n.nodes.get(d.i),S=o.get(d.i),E=S&&n.nodes.has(S)?n.nodes.get(S):n.container;(l||y.parentNode!==E)&&E.appendChild(y)}n.structure=a;let f=null,u=null;for(let d of r){let y=n.nodes.get(d.i);y&&(!u&&y.__awauiFocusable&&(u=y),!f&&Array.isArray(d.st)&&d.st.indexOf("focused")>=0&&(f=y))}let m=f&&f.__awauiFocusable?f:u;for(let d of r){let y=n.nodes.get(d.i);!y||!y.__awauiFocusable||B(y,"tabindex",y===m?"0":"-1")}n.focusedId=f?f.__awauiId:null;let p=f?f.getAttribute("id"):null;if(B(n.container,"aria-activedescendant",p),t.input&&(B(t.input,"aria-activedescendant",p),B(t.input,"aria-label",f&&f.__awauiName||t.canvas.getAttribute("aria-label")||"AwAUI input")),f&&f!==document.activeElement&&(c||ps(n.container,document.activeElement))){n.internalFocus=!0;try{f.focus({preventScroll:!0})}catch{try{f.focus()}catch{}}finally{n.internalFocus=!1}}}async function vo(){try{return await navigator.clipboard.readText()}catch{return null}}async function wo(t){try{return await navigator.clipboard.writeText(t),!0}catch{return!1}}function Vs(t){try{if(typeof document>"u"||typeof URL!="function")return!1;let e=new URL(String(t),document.baseURI||"https://localhost/");if(e.protocol!=="http:"&&e.protocol!=="https:"&&e.protocol!=="mailto:"||typeof globalThis.open!="function")return!1;if(globalThis.open(e.href,"_blank","noopener,noreferrer"))return!0;let r=globalThis.navigator&&globalThis.navigator.userActivation;return!r||r.isActive!==!1}catch{return!1}}function qr(t,e,n,r,i){return[t,encodeURIComponent(e||""),n,encodeURIComponent(r||""),i?1:0].join(Nr)}async function go(t,e){try{return mo(await mv(t,e))}catch{return""}}function mv(t,e){return typeof document>"u"?Promise.resolve([]):new Promise(n=>{let r=document.createElement("input");r.type="file",r.style.display="none",t&&(r.accept=t),r.multiple=!!e;let i=!1,o=()=>{let c=r.files,f=[];if(c)for(let u=0;u<c.length;u++)f.push(c[u]);return f},a=()=>setTimeout(()=>{i||l(o())},300),l=c=>{i||(i=!0,typeof globalThis.removeEventListener=="function"&&globalThis.removeEventListener("focus",a),r.remove(),n(c||[]))};r.addEventListener("change",()=>l(o())),r.addEventListener("cancel",()=>l([])),typeof globalThis.addEventListener=="function"&&globalThis.addEventListener("focus",a),document.body.appendChild(r);try{r.click()}catch{l([])}})}async function bo(t){try{if(typeof globalThis.showSaveFilePicker=="function")try{let r=await globalThis.showSaveFilePicker({suggestedName:t||"download"}),i=r.name||t||"download",o=++Mr;return vn.set(o,{kind:"rw",handle:r,name:i,size:-1,type:"",writable:!0}),qr(o,i,-1,"",!0)}catch(r){if(r&&r.name==="AbortError")return""}let e=t||"download",n=++Mr;return vn.set(n,{kind:"d",name:e,size:-1,type:"",writable:!0}),qr(n,e,-1,"",!0)}catch{return""}}async function xo(t,e,n){let r=vn.get(t);if(!r||!r.writable||n<0)return!1;try{if(n>e.length)return!1;let i=e.slice(0,n);if(r.kind==="rw"&&r.handle&&typeof r.handle.createWritable=="function"){let o=await r.handle.createWritable();return await o.write(i),await o.close(),r.size=n,!0}if(r.kind==="d"){let o=new Blob([i],{type:r.type||"application/octet-stream"}),a=URL.createObjectURL(o),l=document.createElement("a");return l.href=a,l.download=r.name||"download",l.style.display="none",document.body.appendChild(l),l.click(),l.remove(),setTimeout(()=>URL.revokeObjectURL(a),0),r.size=n,!0}return!1}catch{return!1}}var ds=!1;function pv(){return typeof window>"u"||!window.location?"/":(window.location.pathname||"/")+(window.location.search||"")+(window.location.hash||"")}function Ys(){if(ds||typeof window>"u")return;ds=!0;let t=()=>{try{k?.OnHistoryLocationChanged(pv())}catch{}};window.addEventListener("popstate",t,{signal:St?.signal}),window.addEventListener("hashchange",t,{signal:St?.signal})}var Wg=globalThis.__awauiNativeViews??(globalThis.__awauiNativeViews=new Map),ys=new Map;function hv(t){let e=t.nativeOverlay;if(e){t.nativeOverlay=null;for(let[n,r]of ys)r.w===t&&(r.abort.abort(),ys.delete(n));e.abort.abort(),e.resizeObserver?.disconnect(),e.root.remove()}}function Ks(t){ne.get(t)?.nativeOverlay?.reposition()}function Xs(){if(typeof navigator>"u"||typeof window>"u")return null;let t=navigator.windowControlsOverlay;if(!t||!t.visible||typeof t.getTitlebarAreaRect!="function")return null;let e=t.getTitlebarAreaRect();return e?Float64Array.of(window.innerWidth||0,e.x||0,e.y||0,e.width||0,e.height||0):null}function zg(){return typeof location<"u"&&typeof location.search=="string"?location.search:""}function jg(){return typeof location<"u"&&typeof location.href=="string"?location.href:""}var It=class{static yIs(e,n){return gr.C9(e,n)}static wIs(e,n,r){return gr.jL(e,n,r)}static SIs(e,n,r,i){return gr.oQ(e,n,r,i)}};var dv={type:"[AwAUI.Browser]AwAUI.Browser.TextCompositionKind",width:8,unsigned:!0,flags:!1,names:["Start","Update","End"],values:[0n,1n,2n],format:ge},wn=class t{constructor(e){w(this,["[AwAUI.Browser]AwAUI.Browser.CompositionTracker","System.Object"],t.prototype,null,"AwAUI.Browser.CompositionTracker"),this._text="",this.Eye=e}static MaxCommitLength=0;static MaxCompositionLength=0;IO=!1;HDe=0;QDe=0;Eye=null;_text=null;HI(){return this.IO}Lae(e){this.IO=!!e}Handle(e,n,r,i){switch(e|0){case 0:this.Start();break;case 1:this.Update(n,r,i);break;case 2:this.End(n)}}Start(){let e=new xe;if(!this.HI()){this.Lae(1),this._text="",this.HDe=0,this.QDe=0;let n=this.Eye;e=h(xe.ce(0,"",0,0),e),s(n).JOe(g(()=>e,r=>{e=h(r,e)}))}}Update(e,n,r){let i=new xe;this.HI()||this.Start();let o=t.Truncate(e??"",4096),a=s(o).length;if((n|0)<0&&(n=a),(r|0)<0&&(r=n),(n|0)>a&&(n=a),(r|0)>a&&(r=a),(r|0)<(n|0)){let l=r;r=n,n=l}if(!(ke(o,this._text,4)&&(n|0)===(this.QDe|0)&&(r|0)===(this.HDe|0))){this._text=o,this.QDe=n|0,this.HDe=r|0;let l=this.Eye;i=h(xe.ce(1,o,n,r),i),s(l).JOe(g(()=>i,c=>{i=h(c,i)}))}}End(e){let n=new xe,r=t.Truncate(e??"",4096);if(this.HI()){this.Lae(0),this._text="",this.HDe=0,this.QDe=0;let i=this.Eye;n=h(xe.ce(2,r,s(r).length,r.length),n),s(i).JOe(g(()=>n,o=>{n=h(o,n)}))}s(r).length>0&&s(this.Eye).CIs(r)}Reset(){let e=new xe;if(this.HI()){this.Lae(0),this._text="",this.HDe=0,this.QDe=0;let n=this.Eye;e=h(xe.ce(2,"",0,0),e),s(n).JOe(g(()=>e,r=>{e=h(r,e)}))}}static Truncate(e,n){if(s(e).length<=(n|0))return e;let r=n;return(r|0)>0&&Re.gT(Pe(e,r-1|0))&&(r=r-1|0),Te(e,0,r)}},xe=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.TextCompositionEvent","System.IEquatable<[AwAUI.Browser]AwAUI.Browser.TextCompositionEvent>","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.TextCompositionEvent")}tn=0;cD=0;mD=0;dl=null;static ue(e,n){return n??=new t,n.tn=e.tn,n.cD=e.cD,n.mD=e.mD,n.dl=e.dl,n}static Bl(e){let n=new t;return n.tn=e.Kind|0,n.dl=e.Text,n.mD=e.SelectionStart|0,n.cD=e.SelectionEnd|0,n}static ws(e){return{Kind:e.tn>>>0,Text:e.dl,SelectionStart:e.mD,SelectionEnd:e.cD}}static ce(e,n,r,i){let o=new t;return o.le(e,n,r,i),o}le(e,n,r,i){this.tn=e,this.dl=n,this.mD=r|0,this.cD=i|0}Ze(){return this.tn}un(){return this.dl}Hp(){return this.mD}zy(){return this.cD}UIs(e){return(this.Ze()|0)===(e.Ze()|0)&&ke(this.un(),e.un(),4)&&(this.Hp()|0)===(e.Hp()|0)&&(this.zy()|0)===(e.zy()|0)?1:0}Equals(e){let n=new t,r=A(e,"[AwAUI.Browser]AwAUI.Browser.TextCompositionEvent");return r!==null&&(n=Y(r,"[AwAUI.Browser]AwAUI.Browser.TextCompositionEvent",!0),1)?this.UIs(h(n)):0}GetHashCode(){return It.SIs(this.Ze(),_o(fe("System.StringComparer"),this.un()??""),this.Hp(),this.zy())}ToString(){let e=pr(7,4);return _t(e,cr(this.Ze(),dv)),yt(e,' "'),_t(e,this.un()),yt(e,'" ['),_t(e,ct("System.Int32",this.Hp(),!0)),yt(e,","),_t(e,ct("System.Int32",this.zy(),!0)),yt(e,")"),hr(e)}$hashCode(){return this.GetHashCode()}$objectEquals(e){return this.Equals(e)}$objectString(){return this.ToString()}xt(e){return this.Equals(e)}ze(){return this.GetHashCode()}},mt=class t{static Classify(e,n,r){if(n)return 0;if(r)switch(e){case"deleteContentBackward":return 3;case"deleteContentForward":return 4;case"insertParagraph":case"insertLineBreak":return 5}switch(e){case"insertCompositionText":case"deleteCompositionText":case"insertFromComposition":case"deleteByComposition":return 0;case"insertText":case"insertReplacementText":return 2;default:return 1}}static SanitizeCommit(e){if(!e)return"";let n=wn.Truncate(e,1048576),r=0;for(;r<s(n).length&&!t.IsDropped(Pe(n,r));)r=r+1|0;if(r===s(n).length)return n;let i=$t(s(n).length);for(Ho(i,n,0,r);r<s(n).length;)t.IsDropped(Pe(n,r))||H(i,Pe(n,r)),r=r+1|0;return Ke(i)}static IsDropped(e){return(e|0)<32&&(e|0)!==9&&(e|0)!==10||(e|0)===127?1:0}static DeletionRange(e,n,r,i,o){if(!e.qe())return h(e);let a=e.wn();return r?(a|0)<=0?h(e):ut.ce(V.Ct(0,a-(!(s(i).length<2)&&Re.IQ(i.charCodeAt(i.length-1))&&Re.gT(i.charCodeAt(i.length-2))?2:1)|0),a):(a|0)>=(n|0)?h(e):ut.ce(a,V.Rt(n,a+(!(s(o).length<2)&&Re.gT(o.charCodeAt(0))&&Re.IQ(o.charCodeAt(1))?2:1)|0))}};b(new URL("./AwAUI/Browser/TextComposition.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.CompositionTracker",wn.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.TextCompositionEvent",xe.prototype,xe.ue,[],!1]],[],[],["../HashCodeCompat.js","../Platform/TextInput.js"],null);var yv={type:"[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind",width:32,unsigned:!1,flags:!1,names:["Invoke","Focus","Toggle","SetValue","Increment","Decrement","ScrollIntoView","Expand","Collapse","ScrollForward","ScrollBackward"],values:[0n,1n,2n,3n,4n,5n,6n,7n,8n,9n,10n],format:ge},re=class t{static Pzt=0;static get ActionCollapse(){return t.ee(),t.Pzt}static set ActionCollapse(e){t.ee(),t.Pzt=e}static Lzt=0;static get ActionDecrement(){return t.ee(),t.Lzt}static set ActionDecrement(e){t.ee(),t.Lzt=e}static _zt=0;static get ActionExpand(){return t.ee(),t._zt}static set ActionExpand(e){t.ee(),t._zt=e}static kzt=0;static get ActionFocus(){return t.ee(),t.kzt}static set ActionFocus(e){t.ee(),t.kzt=e}static Wzt=0;static get ActionIncrement(){return t.ee(),t.Wzt}static set ActionIncrement(e){t.ee(),t.Wzt=e}static jzt=0;static get ActionInvoke(){return t.ee(),t.jzt}static set ActionInvoke(e){t.ee(),t.jzt=e}static Zzt=0;static get ActionScrollIntoView(){return t.ee(),t.Zzt}static set ActionScrollIntoView(e){t.ee(),t.Zzt=e}static Yzt=0;static get ActionSetValue(){return t.ee(),t.Yzt}static set ActionSetValue(e){t.ee(),t.Yzt=e}static Ozt=0;static get ActionToggle(){return t.ee(),t.Ozt}static set ActionToggle(e){t.ee(),t.Ozt=e}static K1e=0;static get FormatVersion(){return t.ee(),t.K1e}static set FormatVersion(e){t.ee(),t.K1e=e}static Hzt=0;static get LiveAssertive(){return t.ee(),t.Hzt}static set LiveAssertive(e){t.ee(),t.Hzt=e}static Qzt=0;static get LiveOff(){return t.ee(),t.Qzt}static set LiveOff(e){t.ee(),t.Qzt=e}static zzt=0;static get LivePolite(){return t.ee(),t.zzt}static set LivePolite(e){t.ee(),t.zzt=e}static Xzt=0;static get MaxValueLength(){return t.ee(),t.Xzt}static set MaxValueLength(e){t.ee(),t.Xzt=e}static $storages_compositeRoles=null;static get s_compositeRoles(){return t.ee(),t.$storages_compositeRoles}static set s_compositeRoles(e){t.ee(),t.$storages_compositeRoles=e}static $storages_knownStates=null;static get s_knownStates(){return t.ee(),t.$storages_knownStates}static set s_knownStates(e){t.ee(),t.$storages_knownStates=e}static Encode(e,n){if((e??null)===null)throw I(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"snapshot");let r=s(e).U0()??ae("[AwAUI.Platform]AwAUI.Platform.AccessibilityNodeSnapshot[]",Av),i=t.ComputeActiveDescendants(r),o=$t(256+L(r)*192|0),a=x(o,'{"v":'),l=1;x(a,vt(g(()=>l,m=>{l=m|0}),oe("System.Globalization.CultureInfo|System.IFormatProvider")));let c=x(o,',"sv":'),f=s(e).wI();x(c,vt(g(()=>f,m=>{f=m}),oe("System.Globalization.CultureInfo|System.IFormatProvider"))),s(e).dke()&&(x(o,',"r":'),t.AppendString(o,s(e).dke())),x(o,',"n":[');let u=1;for(let m=0;m<(L(r)|0);m++){let p=M(r,m);(p??null)!==null&&p.He()&&(u||H(o,44),u=0,t.AppendNode(o,p,i,n))}return x(o,"]}"),Ke(o)}static ToAriaRole(e){if(!e)return"group";let n=xr(wt(e));switch(n){case"":return"group";case"root":return"application";case"generic":return"group";case"text":case"statictext":return"paragraph";case"image":return"img";case"none":case"presentation":return"presentation";default:if(s(n).length>64)return"group";for(let r=0;r<n.length;r++){let i=n.charCodeAt(r);if(!(i>=97&&i<=122)&&!(i>=48&&i<=57)&&i!==45&&i!==95)return"group"}return n}}static IsKnownState(e){return(e??null)===null?0:yi(t.s_knownStates,e,"System.String")}static ActionCode(e){switch(e|0){case 0:return 0;case 1:return 1;case 2:return 2;case 3:return 3;case 4:return 4;case 5:return 5;case 6:return 6;case 7:return 7;case 8:return 8;default:return-1}}static TryParseAction(e,n){switch(e|0){case 0:return n.set(0),1;case 1:return n.set(1),1;case 2:return n.set(2),1;case 3:return n.set(3),1;case 4:return n.set(4),1;case 5:return n.set(5),1;case 6:return n.set(6),1;case 7:return n.set(7),1;case 8:return n.set(8),1;default:return n.set(0),0}}static CollectActions(e){let n=Je(fe("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>>","System.Collections.Generic.KeyValuePair<System.String, System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),r=e?.U0()??null;if((r??null)===null)return n;for(let i=0;i<(L(r)|0);i++){let o=M(r,i);if((o??null)===null||!o.He())continue;let a=s(o).ax();if((a??null)!==null&&L(a)){let l=yr(L(a),"System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>",yv);for(let c=0;c<(L(a)|0);c++)me(l,M(a,c));ln(n,s(o).He(),l,"System.String")}}return n}static SanitizeValue(e){return mt.SanitizeCommit(e)}static IsActionAllowed(e,n,r){let i;if((e??null)===null||!n||!hi(e,n,g(()=>i,o=>{i=o}),null,"System.String")||(i??null)===null)return 0;for(let o=0;o<(Ie(i)|0);o++)if((At(i,o)|0)===(r|0))return 1;return 0}static AppendNode(e,n,r,i){let o=g(()=>m,P=>{m=P|0}),a,l,c,f,u,m,p=t.ToAriaRole(s(n).yr());x(e,'{"i":'),t.AppendString(e,n.He()),x(e,',"r":'),t.AppendString(e,p),s(n).Je()&&(x(e,',"nm":'),t.AppendString(e,s(n).Je())),s(n).wc()&&(x(e,',"d":'),t.AppendString(e,s(n).wc())),s(n).ie()&&(x(e,',"v":'),t.AppendString(e,s(n).ie()));let d=s(n).Ld();if((d??null)!==null&&((typeof d.Ft=="function"?d.Ft():L(d))|0)>0){let P=0;for(let T=0;T<((typeof d.Ft=="function"?d.Ft():L(d))|0);T++)t.IsKnownState(typeof d.hn=="function"?d.hn(T):M(d,T))&&(P?H(e,44):(x(e,',"st":['),P=1),t.AppendString(e,typeof d.hn=="function"?d.hn(T):M(d,T)));P&&H(e,93)}let y=s(n).ax();if((y??null)!==null&&(L(y)|0)>0){let P=0;for(let T=0;T<(L(y)|0);T++)m=t.ActionCode(M(y,T)),(m|0)>=0&&(P?H(e,44):(x(e,',"a":['),P=1),x(e,vt(o,oe("System.Globalization.CultureInfo|System.IFormatProvider"))));P&&H(e,93)}x(e,',"b":'),t.AppendBounds(e,s(n).Rn()),t.AppendIdArray(e,"c",n.obe());let S=(n.pj()|0)===1?1:(n.pj()|0)!==2?0:2;S&&x(x(e,',"lv":'),vt(g(()=>S,P=>{S=P|0}),oe("System.Globalization.CultureInfo|System.IFormatProvider")));let E=s(n).WE();(E??null)!==null&&(a=E??0,x(x(e,',"lvl":'),vt(g(()=>a,P=>{a=P|0}),oe("System.Globalization.CultureInfo|System.IFormatProvider")))),E=s(n).ude(),(E??null)!==null&&(l=E??0,x(x(e,',"ps":'),vt(g(()=>l,P=>{l=P|0}),oe("System.Globalization.CultureInfo|System.IFormatProvider")))),E=s(n).cde(),(E??null)!==null&&(c=E??0,x(x(e,',"ss":'),vt(g(()=>c,P=>{c=P|0}),oe("System.Globalization.CultureInfo|System.IFormatProvider"))));let j=t.ComputeHasPopup(n,p);(j??null)!==null&&(x(e,',"hp":'),t.AppendString(e,j)),t.IsModalRole(p)&&x(e,',"md":1'),(i??null)!==null&&hi(i,s(n).He(),g(()=>f,P=>{f=P}),null,"System.String")&&f&&(x(e,',"ks":'),t.AppendString(e,f)),de(r,s(n).He(),g(()=>u,P=>{u=P}),null,"System.String")&&(x(e,',"ad":'),t.AppendString(e,u)),t.AppendIdArray(e,"lb",s(n).Mae()),t.AppendIdArray(e,"ct",n.Ade()),t.AppendIdArray(e,"db",n.Pae()),H(e,125)}static AppendIdArray(e,n,r){if((r??null)===null||!(typeof r.Ft=="function"?r.Ft():L(r)))return;let i=0;for(let o=0;o<((typeof r.Ft=="function"?r.Ft():L(r))|0);o++){let a=typeof r.hn=="function"?r.hn(o):M(r,o);a&&(i?H(e,44):(x(x(x(e,',"'),n),'":['),i=1),t.AppendString(e,a))}i&&H(e,93)}static ComputeHasPopup(e,n){switch(n){case"combobox":return"listbox";case"button":case"menuitem":case"tab":case"treeitem":if(t.HasAction(s(e).ax(),7))return"true"}return null}static IsModalRole(e){return e!=="dialog"?e==="alertdialog":1}static HasAction(e,n){if((e??null)===null)return 0;for(let r=0;r<(L(e)|0);r++)if((M(e,r)|0)===(n|0))return 1;return 0}static HasState(e,n){if((e??null)===null)return 0;for(let r=0;r<((typeof e.Ft=="function"?e.Ft():L(e))|0);r++)if(ke(typeof e.hn=="function"?e.hn(r):M(e,r),n,4))return 1;return 0}static ComputeActiveDescendants(e){let n=g(()=>r,a=>{r=a}),r,i=Je(fe("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, System.String>","System.Collections.Generic.KeyValuePair<System.String, System.String>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode");if((e??null)===null||!L(e))return i;let o=Je(fe("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, [AwAUI.Platform]AwAUI.Platform.AccessibilityNodeSnapshot>","System.Collections.Generic.KeyValuePair<System.String, [AwAUI.Platform]AwAUI.Platform.AccessibilityNodeSnapshot>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode");for(let a=0;a<(L(e)|0);a++){let l=M(e,a);(l??null)!==null&&l.He()&&!Rn(o,l.He(),"System.String")&&lt(o,l.He(),l,"System.String")}for(let a=0;a<(L(e)|0);a++){let l=M(e,a);if((l??null)===null||!l.He()||!t.HasState(l.Ld(),"focused"))continue;let c=s(l).rbe(),f=0;for(;c;){let u=f;if(f=u+1|0,u>=1e4||!de(o,c,n,null,"System.String"))break;if(yi(t.s_compositeRoles,t.ToAriaRole(s(r).yr()),"System.String")){Rn(i,s(r).He(),"System.String")||lt(i,s(r).He(),s(l).He(),"System.String");break}c=s(r).rbe()}}return i}static AppendBounds(e,n){H(e,91),t.AppendNumber(e,n.we()),H(e,44),t.AppendNumber(e,n.Ue()),H(e,44),t.AppendNumber(e,n.ge()),H(e,44),t.AppendNumber(e,n.fe()),H(e,93)}static AppendNumber(e,n){!Number.isNaN(n)&&!mr.IsInfinity(n)?n>=0&&n<=16777216&&Math.fround(Math.min(Math.max(n,-2147483648),2147483647)|0)===n?Ar(e,Math.min(Math.max(n,-2147483648),2147483647)|0):x(e,wi(n,"0.####",oe("System.Globalization.CultureInfo|System.IFormatProvider"),"System.Single")):H(e,48)}static AppendString(e,n){H(e,34),s(n);for(let r=0;r<n.length;r++){let i=n.charCodeAt(r);switch(i){case 34:x(e,'\\"');continue;case 92:x(e,"\\\\");continue;case 8:x(e,"\\b");continue;case 12:x(e,"\\f");continue;case 10:x(e,"\\n");continue;case 13:x(e,"\\r");continue;case 9:x(e,"\\t");continue}i>=32&&(i<55296||i>57343)?H(e,i):(x(e,"\\u"),x(e,wi(i,"x4",oe("System.Globalization.CultureInfo|System.IFormatProvider"),"System.Int32")))}H(e,34)}};b(new URL("./AwAUI/Browser/BrowserAriaCodec.js",import.meta.url).href,[],[],[["[AwAUI.Browser]AwAUI.Browser.BrowserAriaCodec",re,[["s_compositeRoles","$storages_compositeRoles",!1],["s_knownStates","$storages_knownStates",!1]]]],["../Platform/AccessibilityBridge.js","./TextComposition.js"],()=>{re.ee=()=>{re.ee=()=>{};try{je(new URL("./AwAUI/Browser/BrowserAriaCodec.js",import.meta.url).href,"[AwAUI.Browser]AwAUI.Browser.BrowserAriaCodec",()=>{let t=Bt(fe("System.StringComparer"),"System.Collections.Generic.HashSet<System.String>",null,"$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode");q(t,"disabled","System.String"),q(t,"checked","System.String"),q(t,"mixed","System.String"),q(t,"selected","System.String"),q(t,"expanded","System.String"),q(t,"pressed","System.String"),q(t,"invalid","System.String"),q(t,"busy","System.String"),q(t,"hidden","System.String"),q(t,"focused","System.String"),q(t,"required","System.String"),q(t,"readonly","System.String"),q(t,"multiselectable","System.String"),q(t,"live","System.String"),re.s_knownStates=t;let e=Bt(fe("System.StringComparer"),"System.Collections.Generic.HashSet<System.String>",null,"$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode");q(e,"application","System.String"),q(e,"combobox","System.String"),q(e,"grid","System.String"),q(e,"group","System.String"),q(e,"listbox","System.String"),q(e,"menu","System.String"),q(e,"menubar","System.String"),q(e,"radiogroup","System.String"),q(e,"row","System.String"),q(e,"searchbox","System.String"),q(e,"tablist","System.String"),q(e,"textbox","System.String"),q(e,"toolbar","System.String"),q(e,"tree","System.String"),q(e,"treegrid","System.String"),re.s_compositeRoles=e})}catch(t){let e=Qe("[AwAUI.Browser]AwAUI.Browser.BrowserAriaCodec",t);throw re.ee=()=>{throw e},e}}});function Av(t){return F(null,t,"[AwAUI.Platform]AwAUI.Platform.AccessibilityNodeSnapshot",null)}var Qs={type:"[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind",width:32,unsigned:!1,flags:!1,names:["Invoke","Focus","Toggle","SetValue","Increment","Decrement","ScrollIntoView","Expand","Collapse","ScrollForward","ScrollBackward"],values:[0n,1n,2n,3n,4n,5n,6n,7n,8n,9n,10n],format:ge},zn=class t{constructor(e,n,r){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserAriaCache","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserAriaCache"),this.ane=he("System.Collections.Generic.List<System.Int32>","System.Int32"),this.n0e=he("System.Collections.Generic.List<System.ValueTuple<System.Int32, [AwAUI.Foundation]AwAUI.Rect>>","System.ValueTuple<System.Int32, [AwAUI.Foundation]AwAUI.Rect>"),this.$e=e,this.s0=n,this.cX=r}ane=null;n0e=null;s0=null;cX=null;$e=null;static Capture(e){let n=g(()=>r,f=>{r=f|0}),r,i=s(e).U0();if((i??null)===null)return null;let o=F(null,L(i),"[AwAUI.Platform]AwAUI.Platform.AccessibilityNodeSnapshot",null),a=pa(L(i),fe("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, System.Int32>","System.Collections.Generic.KeyValuePair<System.String, System.Int32>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),l=F($(Int32Array),L(i),"System.Int32",null);for(let f=0;f<(L(i)|0);f++){let u=M(i,f);if((u??null)===null||!u.He()||Rn(a,u.He(),"System.String"))return null;lt(a,u.He(),f,"System.String"),gt(l,f,-1,!1);let m=new Ca,p=u.He();m.ut(p);let d=u.rbe();m.sRt(d);let y=u.yr();m.rs(y);let S=u.Je();m.si(S);let E=u.wc();m.Ca(E);let j=u.ie();m.Ie(j);let P=u.pj();m.cke(P);let T=u.WE();m.c$(T);let _=u.ude();m.mke(_);let O=u.cde();m.Ike(O);let Q=t.Tye(u.Ld());m.O$e(Q);let Le=t.Copy(u.ax());m.pz(Le);let it=t.Tye(u.obe());m.lRt(it);let ot=t.Tye(u.Mae());m.oke(ot);let Rt=t.Tye(u.Ade());m.Ake(Rt);let ht=t.Tye(u.Pae());m.uke(ht),gt(o,f,m,!1)}for(let f=0;f<o.length;f++){let u=s(U(o,f,!1)).obe();for(let m=0;m<((typeof s(u).Ft=="function"?u.Ft():L(u))|0);m++){let p=typeof s(u).hn=="function"?u.hn(m):M(u,m);p&&de(a,p,n,0,"System.String")&&(l[r|0]??va())<0&&gt(l,r,f,!1)}}let c=new t(s(e).dke(),o,l);for(let f=0;f<o.length;f++){let u=U(o,f,!1),m=c.LocalBounds(i,f);s(u).uD(m)}return c}EncodeFull(e){let n=new Ea;n.Gce(e);let r=s(this).$e;n.iRt(r);let i=this.s0;return n.rRt(i),re.Encode(n,null)}LocalBounds(e,n){let r=new Ve,i=s(M(e,n)).Rn(),o=U(this.cX,n,!1)|0;if((o|0)>=0){let a=M(e,o);if((a??null)!==null)return r=h(a.Rn(),r),i.Offset(Math.fround(-t.Coordinate(r.we())),Math.fround(-t.Coordinate(r.Ue())))}return h(i)}static Coordinate(e){return!Number.isNaN(e)&&!mr.IsInfinity(e)?e:0}EncodeChanges(e,n){let r=new Ve;if(Ye(this.ane),Ye(this.n0e),(s(e).dke()??null)===(this.$e??null)){let i=s(e).U0();if((i??null)!==null&&(L(i)|0)===s(this.s0).length){let o=0;for(;o<s(this.s0).length;){let l=U(this.s0,o,!1),c=M(i,o);if((c??null)!==null&&(s(l).He()??null)===(c.He()??null)&&(l.rbe()??null)===(c.rbe()??null)&&(l.yr()??null)===(c.yr()??null)&&(l.pj()|0)===(c.pj()|0)){let f=s(l).WE(),u=c.WE();if(((f??0)|0)===((u??0)|0)&((f??null)!==null|0)===((u??null)!==null|0)&&(u=s(l).ude(),f=c.ude(),((u??0)|0)===((f??0)|0)&((u??null)!==null|0)===((f??null)!==null|0)&&(f=s(l).cde(),u=c.cde(),((f??0)|0)===((u??0)|0)&((f??null)!==null|0)===((u??null)!==null|0)&&t.EqualBrowserActions(s(l).ax(),c.ax())&&t.zDe(l.obe(),c.obe())&&t.zDe(l.Mae(),c.Mae())&&t.zDe(l.Ade(),c.Ade())&&t.zDe(l.Pae(),c.Pae())))){if(!(!((s(l).Je()??null)!==(c.Je()??null)||(l.wc()??null)!==(c.wc()??null))&&(l.ie()??null)===(c.ie()??null)&&t.zDe(l.Ld(),c.Ld()))){if(!n||!t.EqualExceptSelected(s(l).Ld(),c.Ld())||re.HasState(c.Ld(),"password"))return null;me(this.ane,o)}let m=this.LocalBounds(i,o);if(r=h(s(l).Rn(),r),!r.wp(h(m))){if(!n)return null;me(this.n0e,To("System.ValueTuple<System.Int32, [AwAUI.Foundation]AwAUI.Rect>",2,[o,h(m)]))}o=o+1|0;continue}}return null}if(!Ie(this.n0e)&&!Ie(this.ane))return"";let a=Ar(x($t(512),'{"v":'),1);if(Ie(this.ane)){x(a,',"edits":[');for(let l=0;l<(Ie(this.ane)|0);l++){l&&H(a,44);let c=M(i,At(this.ane,l));H(a,91),re.AppendString(a,s(c).He()),t.vAt(a,c.Je()),t.vAt(a,c.wc()),t.vAt(a,c.ie()),x(a,re.HasState(c.Ld(),"selected")?",true]":",false]")}x(a,'],"moves":[')}else x(a,',"bounds":[');for(let l=0;l<(Ie(this.n0e)|0);l++){l&&H(a,44);let c=h(At(this.n0e,l));H(a,91),re.AppendString(a,s(U(this.s0,Cn(c,1),!1)).He()),H(a,44),re.AppendBounds(a,h(Cn(c,2))),H(a,93)}return Ke(x(a,"]}"))}}return null}CommitChanges(e){let n=le(this.n0e);{let i=null;try{for(;ue(n);){let o=h(ce(n)),a=U(this.s0,Cn(o,1),!1),l=h(Cn(o,2));s(a).uD(l)}}catch(o){throw i=N(o),o}finally{se(n),i!==null&&W(i)}}let r=le(this.ane);{let i=null;try{for(;ue(r);){let o=ce(r),a=U(this.s0,o,!1),l=M(s(e).U0(),o),c=s(l).Je();s(a).si(c);let f=l.wc();a.Ca(f);let u=l.ie();a.Ie(u);let m=t.Tye(l.Ld());a.O$e(m)}}catch(o){throw i=N(o),o}finally{se(r),i!==null&&W(i)}}}static EqualExceptSelected(e,n){let r=0;(n??null)===null&&(n=ae("System.String[]",$s));for(let i=0;i<((typeof s(e).Ft=="function"?e.Ft():L(e))|0);i++)if((typeof s(e).hn=="function"?e.hn(i):M(e,i))!=="selected"){for(;r<((typeof s(n).Ft=="function"?n.Ft():L(n))|0)&&(typeof s(n).hn=="function"?n.hn(r):M(n,r))==="selected";)r=r+1|0;if(r!==((typeof s(n).Ft=="function"?n.Ft():L(n))|0)){let o=typeof s(e).hn=="function"?e.hn(i):M(e,i),a=r;if(r=a+1|0,(o??null)===((typeof s(n).hn=="function"?n.hn(a):M(n,a))??null))continue}return 0}for(;r<((typeof s(n).Ft=="function"?n.Ft():L(n))|0)&&(typeof s(n).hn=="function"?n.hn(r):M(n,r))==="selected";)r=r+1|0;return r===((typeof s(n).Ft=="function"?n.Ft():L(n))|0)?1:0}static Copy(e){if((e??null)===null||!L(e))return ae("[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind[]",vv);let n=Ue(F($(Int32Array),L(e),"[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind",null),null,Qs);for(let r=0;r<n.length;r++)gt(n,r,M(e,r)|0,!1);return n}static Tye(e){if((e??null)===null||!(typeof e.Ft=="function"?e.Ft():L(e)))return ae("System.String[]",$s);let n=Ue(F(null,typeof e.Ft=="function"?e.Ft():L(e),"System.String",null),["System.Collections.Generic.IReadOnlyList<System.String>"]);for(let r=0;r<n.length;r++)gt(n,r,typeof e.hn=="function"?e.hn(r):M(e,r),!1);return n}static EqualBrowserActions(e,n){let r=g(()=>a,c=>{a=c|0}),i=g(()=>l,c=>{l=c|0}),o;if(t.Equal(e,n))return 1;let a=0,l=0;do if(o=t.Jzt(e,r),o!==t.Jzt(n,i))return 0;while(o>=0);return 1}static Equal(e,n){if(e===n)return 1;let r=L(e);if((r|0)!==(((n??null)===null?0:L(n))|0))return 0;for(let i=0;i<(r|0);i++)if(!He(pe("System.Collections.Generic.EqualityComparer<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>","[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind"),M(e,i),M(n,i),"[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind"))return 0;return 1}static zDe(e,n){if(e===n)return 1;let r=typeof s(e).Ft=="function"?e.Ft():L(e);if((r|0)!==(((n??null)===null?0:typeof n.Ft=="function"?n.Ft():L(n))|0))return 0;for(let i=0;i<(r|0);i++)if((typeof s(e).hn=="function"?e.hn(i):M(e,i))!==(typeof s(n).hn=="function"?n.hn(i):M(n,i)))return 0;return 1}static vAt(e,n){H(e,44),n?re.AppendString(e,n):x(e,"null")}static Jzt(e,n){for(;(e??null)!==null&&(n.get()|0)<(L(e)|0);){let r=n.get(),i=r+1|0;n.set(i);let o=re.ActionCode(M(e,r));if(o>=0)return o}return-1}};b(new URL("./AwAUI/Browser/BrowserAriaCache.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserAriaCache",zn.prototype,null,[],!1]],[],[],["../Platform/AccessibilityBridge.js","../Rect.js","./BrowserAriaCodec.js"],null);function $s(t){return Ue(F(null,t,"System.String",null),["System.Collections.Generic.IReadOnlyList<System.String>"])}function vv(t){return Ue(F($(Int32Array),t,"[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind",null),null,Qs)}var jn=class t extends Cr{constructor(e){super(),w(this,["[AwAUI.Browser]AwAUI.Browser.Accessibility.BrowserAccessibilityBridge","System.IDisposable","[AwAUI.Platform]AwAUI.Platform.AccessibilityBridge","System.Object"],t.prototype,null,"AwAUI.Browser.Accessibility.BrowserAccessibilityBridge"),this.XDe=Je(fe("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>>","System.Collections.Generic.KeyValuePair<System.String, System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),this.DAt=!0,Cr.prototype.le.call(this),this._handle=e|0}XDe=null;_cache=null;er=!1;iV=!1;_handle=0;DAt=!1;static TryCreate(e){if(t.IsDisabledByEnvironment())return null;let n=new t(e);{let r=D(i=>{try{if((()=>{let o=A(i,"System.Exception");return o!==null&&A(o,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{n.iV=!!qs(e)}finally{C(r)}}catch(i){if(R(r,i)===0)n.iV=!1;else throw i}}return n.iV?n:null}static IsDisabledByEnvironment(){{let e=D(n=>{try{if((()=>{let r=A(n,"System.Exception");return r!==null&&A(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{return ke(Zo("AWAUI_BROWSER_A11Y"),"0",4)}finally{C(e)}}catch(n){if(R(e,n)===0)return 0;throw n}}}Update(e){let n,r,i;if(!(!this.iV||this.er||(e??null)===null)){{let o=D(a=>{try{if((()=>{let l=A(a,"System.Exception");return l!==null&&A(l,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let a=this._cache;if((a??null)!==null){let l=this.DAt,c=a.EncodeChanges(e,l);if((c??null)!==null){if(!c.length)return;if(this.TryPublish(c)){a.CommitChanges(e);return}this.DAt=!1}}r=zn.Capture(e),n=r?.EncodeFull(e.wI())??re.Encode(e,null),i=re.CollectActions(e)}finally{C(o)}}catch(a){if(R(o,a)===0)return;throw a}}this.TryPublish(n)?(this._cache=r,this.XDe=i):(this.iV=!1,this._cache=null,Ii(this.XDe))}}TryPublish(e){{let n=D(r=>{try{if((()=>{let i=A(r,"System.Exception");return i!==null&&A(i,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{return Ns(this._handle,e)}finally{C(n)}}catch(r){if(R(n,r)===0)return 0;throw r}}}HandleAction(e,n,r){let i;if(s(this).iV&&!this.er&&e&&re.TryParseAction(n,g(()=>i,o=>{i=o|0}))&&re.IsActionAllowed(this.XDe,e,i)){let o=(i|0)!==3?null:re.SanitizeValue(r);Cr.prototype.RaiseActionRequested.call(this,new Ia(e,i,o))}}HandleFocus(e){t.prototype.HandleAction.call(this,e,1,null)}Dispose(){if(!s(this).er){s(this).er=!0,this.iV=!1,Ii(this.XDe),this._cache=null;{let e=D(n=>{try{if((()=>{let r=A(n,"System.Exception");return r!==null&&A(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{Ws(s(this)._handle)}finally{C(e)}}catch(n){if(R(e,n)!==0)throw n}}}}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}};b(new URL("./AwAUI/Browser/Accessibility/BrowserAccessibilityBridge.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.Accessibility.BrowserAccessibilityBridge",jn.prototype,null,[],!1]],[],[],["../../Platform/AccessibilityBridge.js","../BrowserAriaCache.js","../BrowserAriaCodec.js"],null);var ve=class t{static $storageMap=null;static get Map(){return t.ee(),t.$storageMap}static set Map(e){t.ee(),t.$storageMap=e}static oXt=0;static get MaxCodeLength(){return t.ee(),t.oXt}static set MaxCodeLength(e){t.ee(),t.oXt=e}static Build(){let e=g(()=>n,r=>{n=h(r,n)}),n=new Hn;return n.m=Je(fe("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, [AwAUI.Platform]AwAUI.Platform.PhysicalKey>","System.Collections.Generic.KeyValuePair<System.String, [AwAUI.Platform]AwAUI.Platform.PhysicalKey>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),t.Sl(1,"KeyA",e),t.Sl(2,"KeyB",e),t.Sl(3,"KeyC",e),t.Sl(4,"KeyD",e),t.Sl(5,"KeyE",e),t.Sl(6,"KeyF",e),t.Sl(7,"KeyG",e),t.Sl(8,"KeyH",e),t.Sl(9,"KeyI",e),t.Sl(10,"KeyJ",e),t.Sl(11,"KeyK",e),t.Sl(12,"KeyL",e),t.Sl(13,"KeyM",e),t.Sl(14,"KeyN",e),t.Sl(15,"KeyO",e),t.Sl(16,"KeyP",e),t.Sl(17,"KeyQ",e),t.Sl(18,"KeyR",e),t.Sl(19,"KeyS",e),t.Sl(20,"KeyT",e),t.Sl(21,"KeyU",e),t.Sl(22,"KeyV",e),t.Sl(23,"KeyW",e),t.Sl(24,"KeyX",e),t.Sl(25,"KeyY",e),t.Sl(26,"KeyZ",e),t.Sl(27,"Digit0",e),t.Sl(28,"Digit1",e),t.Sl(29,"Digit2",e),t.Sl(30,"Digit3",e),t.Sl(31,"Digit4",e),t.Sl(32,"Digit5",e),t.Sl(33,"Digit6",e),t.Sl(34,"Digit7",e),t.Sl(35,"Digit8",e),t.Sl(36,"Digit9",e),t.Sl(37,"Enter",e),t.Sl(38,"Escape",e),t.Sl(39,"Backspace",e),t.Sl(40,"Tab",e),t.Sl(41,"Space",e),t.Sl(42,"Minus",e),t.Sl(43,"Equal",e),t.Sl(44,"BracketLeft",e),t.Sl(45,"BracketRight",e),t.Sl(46,"Backslash",e),t.Sl(47,"Semicolon",e),t.Sl(48,"Quote",e),t.Sl(49,"Backquote",e),t.Sl(50,"Comma",e),t.Sl(51,"Period",e),t.Sl(52,"Slash",e),t.Sl(53,"CapsLock",e),t.Sl(54,"F1",e),t.Sl(55,"F2",e),t.Sl(56,"F3",e),t.Sl(57,"F4",e),t.Sl(58,"F5",e),t.Sl(59,"F6",e),t.Sl(60,"F7",e),t.Sl(61,"F8",e),t.Sl(62,"F9",e),t.Sl(63,"F10",e),t.Sl(64,"F11",e),t.Sl(65,"F12",e),t.Sl(66,"Insert",e),t.Sl(67,"Delete",e),t.Sl(68,"Home",e),t.Sl(69,"End",e),t.Sl(70,"PageUp",e),t.Sl(71,"PageDown",e),t.Sl(72,"ArrowLeft",e),t.Sl(73,"ArrowRight",e),t.Sl(74,"ArrowUp",e),t.Sl(75,"ArrowDown",e),t.Sl(76,"ShiftLeft",e),t.Sl(77,"ShiftRight",e),t.Sl(78,"ControlLeft",e),t.Sl(79,"ControlRight",e),t.Sl(80,"AltLeft",e),t.Sl(81,"AltRight",e),t.Sl(82,"MetaLeft",e),t.Sl(83,"MetaRight",e),t.Sl(84,"ContextMenu",e),t.Sl(85,"NumLock",e),t.Sl(86,"Numpad0",e),t.Sl(87,"Numpad1",e),t.Sl(88,"Numpad2",e),t.Sl(89,"Numpad3",e),t.Sl(90,"Numpad4",e),t.Sl(91,"Numpad5",e),t.Sl(92,"Numpad6",e),t.Sl(93,"Numpad7",e),t.Sl(94,"Numpad8",e),t.Sl(95,"Numpad9",e),t.Sl(96,"NumpadAdd",e),t.Sl(97,"NumpadSubtract",e),t.Sl(98,"NumpadMultiply",e),t.Sl(99,"NumpadDivide",e),t.Sl(100,"NumpadDecimal",e),t.Sl(101,"NumpadEnter",e),t.Sl(102,"NumpadEqual",e),t.Sl(103,"NumpadComma",e),t.Sl(104,"IntlBackslash",e),t.Sl(105,"IntlRo",e),t.Sl(106,"IntlYen",e),t.Sl(107,"PrintScreen",e),t.Sl(108,"ScrollLock",e),t.Sl(109,"Pause",e),t.Sl(110,"F13",e),t.Sl(111,"F14",e),t.Sl(112,"F15",e),t.Sl(113,"F16",e),t.Sl(114,"F17",e),t.Sl(115,"F18",e),t.Sl(116,"F19",e),t.Sl(117,"F20",e),t.Sl(118,"F21",e),t.Sl(119,"F22",e),t.Sl(120,"F23",e),t.Sl(121,"F24",e),t.Sl(82,"OSLeft",e),t.Sl(83,"OSRight",e),n.m}static ToPhysicalKey(e){let n;return!e||e.length>32?0:de(t.Map,e,g(()=>n,r=>{n=r|0}),0,"System.String")?n:0}static ToModifiers(e){let n=0;return e&1&&(n=1),e&2&&(n|=2),e&4&&(n|=4),e&8&&(n|=8),n}static ToKeyModifiers(e,n){let r=t.ToModifiers(e);return gn.IsAltGraphText(r,n,(e&16)!==0?1:0)?((r&6)===6?r&249:r&251)|16:r}static ToLogicalKey(e){if(!e||e.length>32)return null;for(let n=0;n<e.length;n++){let r=e.charCodeAt(n);if(r<32||r===127)return null}return e}static Sl(e,n,r){lt(r.get().m,n,e,"System.String")}},Hn=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.DomKeyMap/<>c__DisplayClass2_0","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.DomKeyMap/<>c__DisplayClass2_0")}m=null;static ue(e,n){return n??=new t,n.m=e.m,n}},gn=class t{static ImeProcessKeyCode=0;static ShouldForward(e,n){return!e&&(n|0)!==229?1:0}static ShouldPreventDefault(e,n,r,i,o,a){if(!t.ShouldForward(r,i)||t.IsAltGraphText(n,o,a))return 0;let l=(n&10)!==0?1:0;switch(e|0){case 58:case 65:case 3:case 18:case 22:case 24:return 0;case 9:case 10:return((!l||!(n&5))&&l)|0;case 37:case 38:case 39:case 40:case 66:case 67:case 68:case 69:case 70:case 71:case 72:case 73:case 74:case 75:case 101:return 1;default:return l}}static IsAltGraphText(e,n,r){return e&8||!r&&((e&6)!==6||(n??null)!==null&&n.length===1&&t.IsAsciiLetterOrDigit(n.charCodeAt(0)))?0:n!=="Dead"?t.IsPrintableKeyValue(n):1}static IsAsciiLetterOrDigit(e){return(e|0)>=97&&(e|0)<=122||(e|0)>=65&&(e|0)<=90||(e|0)>=48&&(e|0)<=57?1:0}static IsPrintableKeyValue(e){return(e??null)===null?0:e.length===1?!Re.sze(e.charCodeAt(0))&&(Re.ZSe(e.charCodeAt(0))|0)===0?1:0:e.length===2?Re.lze(e.charCodeAt(0),e.charCodeAt(1)):0}};b(new URL("./AwAUI/Browser/DomKeyMap.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.DomKeyMap/<>c__DisplayClass2_0",Hn.prototype,Hn.ue,[],!1]],[],[["[AwAUI.Browser]AwAUI.Browser.DomKeyMap",ve,[["Map","$storageMap",!1]]]],[],()=>{ve.ee=()=>{ve.ee=()=>{};try{je(new URL("./AwAUI/Browser/DomKeyMap.js",import.meta.url).href,"[AwAUI.Browser]AwAUI.Browser.DomKeyMap",()=>{ve.Map=ve.Build()})}catch(t){let e=Qe("[AwAUI.Browser]AwAUI.Browser.DomKeyMap",t);throw ve.ee=()=>{throw e},e}}});var X=class t{static CompositionEnd=0;static CompositionStart=0;static CompositionUpdate=0;static DeltaLine=0;static DeltaPage=0;static DeltaPixel=0;static DeviceMouse=0;static DevicePen=0;static DeviceTouch=0;static MaxCoordinate=0;static ModAlt=0;static ModAltGraph=0;static ModControl=0;static ModMeta=0;static ModShift=0;static PointerCancel=0;static PointerDown=0;static PointerEnter=0;static PointerLeave=0;static PointerMove=0;static PointerUp=0;static WheelLineStep=0;static IsFinite(e){return!Number.isNaN(e)&&Math.abs(e)!==1/0?1:0}static Sanitize(e,n,r,i){return t.IsFinite(e)?e<n?n:e>r?r:e:i}static ToTimeSpan(e){return!t.IsFinite(e)||e<=0?h(at.Zero):(e>9e12&&(e=9e12),at.FromTicks(na(e*1e4)))}};var zr=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.DomGestureSample","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.DomGestureSample")}Vye=0;$V=0;tn=0;Qo=0;VA=0;ZA=0;Mb=0;pG=0;yG=0;Nye=0;$backing$Scale=0;wG=0;static ue(e,n){return n??=new t,n.Vye=e.Vye,n.$V=e.$V,n.tn=e.tn,n.Qo=e.Qo,n.VA=e.VA,n.ZA=e.ZA,n.Mb=e.Mb,n.pG=e.pG,n.yG=e.yG,n.Nye=e.Nye,n.$backing$Scale=e.$backing$Scale,n.wG=e.wG,n}$fieldsEqual(e){return!(!v(this.tn,e.tn,"System.Int32")||!v(this.Mb,e.Mb,"System.Int32")||!v(this.VA,e.VA,"System.Double")||!v(this.ZA,e.ZA,"System.Double")||!v(this.yG,e.yG,"System.Double")||!v(this.pG,e.pG,"System.Double")||!v(this.$backing$Scale,e.$backing$Scale,"System.Double")||!v(this.$V,e.$V,"System.Double")||!v(this.Nye,e.Nye,"System.Double")||!v(this.Vye,e.Vye,"System.Double")||!v(this.Qo,e.Qo,"System.Int32")||!v(this.wG,e.wG,"System.Double"))}$hashCode(){return K(this.tn,"System.Int32")}static ce(e,n,r,i,o,a,l,c,f,u,m,p){let d=new t;return d.le(e,n,r,i,o,a,l,c,f,u,m,p),d}le(e,n,r,i,o,a,l,c,f,u,m,p){this.tn=e|0,this.Mb=n|0,this.VA=r,this.ZA=i,this.yG=o,this.pG=a,this.$backing$Scale=l,this.$V=c,this.Nye=f,this.Vye=u,this.Qo=m|0,this.wG=p}Ze(){return this.tn}eN(){return this.Mb}Oa(){return this.VA}ei(){return this.ZA}qDe(){return this.yG}$De(){return this.pG}Ma(){return this.$backing$Scale}ebe(){return this.$V}QIs(){return this.Nye}IXt(){return this.Vye}Ll(){return this.Qo}r0e(){return this.wG}},jr=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.DomPointerSample","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.DomPointerSample")}Ez=0;lU=0;_E=0;tn=0;Qo=0;VA=0;ZA=0;$backing$PointerId=0;tN=0;pG=0;yG=0;wG=0;static ue(e,n){return n??=new t,n.Ez=e.Ez,n.lU=e.lU,n._E=e._E,n.tn=e.tn,n.Qo=e.Qo,n.VA=e.VA,n.ZA=e.ZA,n.$backing$PointerId=e.$backing$PointerId,n.tN=e.tN,n.pG=e.pG,n.yG=e.yG,n.wG=e.wG,n}$fieldsEqual(e){return!(!v(this.tn,e.tn,"System.Int32")||!v(this._E,e._E,"System.Int32")||!v(this.$backing$PointerId,e.$backing$PointerId,"System.Int32")||!v(this.VA,e.VA,"System.Double")||!v(this.ZA,e.ZA,"System.Double")||!v(this.yG,e.yG,"System.Double")||!v(this.pG,e.pG,"System.Double")||!v(this.Ez,e.Ez,"System.Int32")||!v(this.lU,e.lU,"System.Int32")||!v(this.tN,e.tN,"System.Double")||!v(this.Qo,e.Qo,"System.Int32")||!v(this.wG,e.wG,"System.Double"))}$hashCode(){return K(this.tn,"System.Int32")}static ce(e,n,r,i,o,a,l,c,f,u,m,p){let d=new t;return d.le(e,n,r,i,o,a,l,c,f,u,m,p),d}le(e,n,r,i,o,a,l,c,f,u,m,p){this.tn=e|0,this._E=n|0,this.$backing$PointerId=r|0,this.VA=i,this.ZA=o,this.yG=a,this.pG=l,this.Ez=c|0,this.lU=f|0,this.tN=u,this.Qo=m|0,this.wG=p}Ze(){return this.tn}tc(){return this._E}gs(){return this.$backing$PointerId}Oa(){return this.VA}ei(){return this.ZA}qDe(){return this.yG}$De(){return this.pG}j2(){return this.Ez}aU(){return this.lU}ske(){return this.tN}Ll(){return this.Qo}r0e(){return this.wG}},Hr=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.DomWheelSample","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.DomWheelSample")}lU=0;pee=0;xR=0;vR=0;Fye=0;Qo=0;VA=0;ZA=0;pG=0;yG=0;wG=0;static ue(e,n){return n??=new t,n.lU=e.lU,n.pee=e.pee,n.xR=e.xR,n.vR=e.vR,n.Fye=e.Fye,n.Qo=e.Qo,n.VA=e.VA,n.ZA=e.ZA,n.pG=e.pG,n.yG=e.yG,n.wG=e.wG,n}$fieldsEqual(e){return!(!v(this.VA,e.VA,"System.Double")||!v(this.ZA,e.ZA,"System.Double")||!v(this.yG,e.yG,"System.Double")||!v(this.pG,e.pG,"System.Double")||!v(this.xR,e.xR,"System.Double")||!v(this.vR,e.vR,"System.Double")||!v(this.pee,e.pee,"System.Int32")||!v(this.Fye,e.Fye,"System.Double")||!v(this.lU,e.lU,"System.Int32")||!v(this.Qo,e.Qo,"System.Int32")||!v(this.wG,e.wG,"System.Double"))}$hashCode(){return K(this.VA,"System.Double")}static ce(e,n,r,i,o,a,l,c,f,u,m){let p=new t;return p.le(e,n,r,i,o,a,l,c,f,u,m),p}le(e,n,r,i,o,a,l,c,f,u,m){this.VA=e,this.ZA=n,this.yG=r,this.pG=i,this.xR=o,this.vR=a,this.pee=l|0,this.Fye=c,this.lU=f|0,this.Qo=u|0,this.wG=m}Oa(){return this.VA}ei(){return this.ZA}qDe(){return this.yG}$De(){return this.pG}uO(){return this.xR}cO(){return this.vR}kAt(){return this.pee}zIs(){return this.Fye}aU(){return this.lU}Ll(){return this.Qo}r0e(){return this.wG}},bn=class t{static TryTranslate(e,n,r){let i,o=t.ToButtons(e.get().aU()),a=t.ToButton(e.get().j2());switch(e.get().Ze()|0){case 0:i=0;break;case 1:i=1;break;case 3:i=3,a=0;break;case 4:i=4,a=0;break;case 5:i=5,a=0;break;case 2:a?i=o&a?0:1:i=2;break;default:return r.set(new Mt),0}switch(i){case 1:o&=~a&255;break;case 0:o|=a}let l=t.ToDevice(e.get().tc()),c=t.ToLogical(e.get().Oa(),e.get().ei(),e.get().qDe(),e.get().$De(),h(n)),f=globalThis.Math.fround(X.Sanitize(e.get().ske(),0,1,o?.5:0));return r.set(Mt.ZBt(i,l,BigInt(e.get().gs()),c,a,o,ve.ToModifiers(e.get().Ll()),X.ToTimeSpan(e.get().r0e()),f,0,0,0)),1}static XIs(e,n,r){let i,o,a=X.Sanitize(e.get().uO(),-1e7,1e7,0),l=X.Sanitize(e.get().cO(),-1e7,1e7,0);switch(e.get().kAt()|0){case 1:a*=40,l*=40;break;case 2:a*=n.ge()>0?n.ge():800,l*=n.fe()>0?n.fe():600;break}let c=globalThis.Math.fround(X.Sanitize(-a,-1e7,1e7,0)),f=globalThis.Math.fround(X.Sanitize(-l,-1e7,1e7,0)),u=t.ToLogical(e.get().Oa(),e.get().ei(),e.get().qDe(),e.get().$De(),h(n));switch(e.get().kAt()|0){case 1:i=1;break;case 2:i=2;break;default:i=0}if(t.IsPreciseWheel(e.get().kAt(),e.get().zIs()))o=1;else if(i)o=0;else{let d=e.get().r0e()-r.get();o=d>=0&&d<=80?1:0}let m=r,p=o?e.get().r0e():-1/0;return m.set(p),Mt.CreateWheel(h(u),c,f,i,o,0,0,t.ToButtons(e.get().aU()),ve.ToModifiers(e.get().Ll()),X.ToTimeSpan(e.get().r0e()),0,0n)}static IsPreciseWheel(e,n){if(e)return 0;if(!X.IsFinite(n)||n===0)return 1;{let r=V.IEEERemainder(n,120);return globalThis.Math.abs(r)>1e-6?1:0}}static ToLogical(e,n,r,i,o){let a=X.Sanitize(e,-1e7,1e7,0),l=X.Sanitize(n,-1e7,1e7,0);X.IsFinite(r)&&r>.001&&o.ge()>0&&(a*=o.ge()/r),X.IsFinite(i)&&i>.001&&o.fe()>0&&(l*=o.fe()/i);let c=X.Sanitize(a,-1e7,1e7,0),f=X.Sanitize(l,-1e7,1e7,0);return dr.ce(globalThis.Math.fround(c),globalThis.Math.fround(f))}static ToDevice(e){switch(e|0){case 1:return 1;case 2:return 2;default:return 0}}static ToButton(e){switch(e|0){case 0:return 1;case 1:return 4;case 2:return 2;case 3:return 8;case 4:return 16;default:return 0}}static ToButtons(e){let n=0;return e&1&&(n=1),e&2&&(n|=2),e&4&&(n|=4),e&8&&(n|=8),e&16&&(n|=16),n}static TranslateGesture(e,n){let r,i=t.ToLogical(e.get().Oa(),e.get().ei(),e.get().qDe(),e.get().$De(),h(n)),o=ve.ToModifiers(e.get().Ll()),a=X.ToTimeSpan(e.get().r0e());switch(e.get().eN()|0){case 1:r=1;break;case 2:r=2;break;case 3:r=3;break;case 4:r=4;break;default:r=0}switch(e.get().Ze()|0){case 1:return Ot.CreateRotate(r,h(i),globalThis.Math.fround(e.get().QIs()),globalThis.Math.fround(e.get().IXt()),o,h(a),2);case 2:return Ot.CreateSwipe(r,h(i),globalThis.Math.fround(e.get().ebe()),globalThis.Math.fround(e.get().IXt()),o,h(a),0);case 3:return Ot.CreateSmartMagnify(h(i),o,h(a));default:return Ot.CreatePinch(r,h(i),globalThis.Math.fround(e.get().Ma()),globalThis.Math.fround(e.get().ebe()),o,h(a),2)}}};b(new URL("./AwAUI/Browser/PointerTranslator.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.DomGestureSample",zr.prototype,zr.ue,[],!1],["[AwAUI.Browser]AwAUI.Browser.DomPointerSample",jr.prototype,jr.ue,[],!1],["[AwAUI.Browser]AwAUI.Browser.DomWheelSample",Hr.prototype,Hr.ue,[],!1]],[],[],["../Platform/GestureInput.js","../Platform/Input.js","../Point.js","./DomKeyMap.js","./DomProtocol.js"],null);var Se=class{aXt=null;iXt=null;wU(){return s(this).aXt}ujt(e){this.aXt=e}SetClientSize(e){}mYe(){return 0}Jjn(){return 0}cjt(){return this.iXt}mjt(e){this.iXt=e}Kjn(){return 0}kIs(){return 0}qjn(){return this.kIs()?1:0}E_n(){return 0}Hst(){return 0}Dispose(){this.Close()}le(){}};function So(t,e,n,r){ha(t),ln(da(t),e,n,r)}var qe=class t{static AllEffects=0;static DropKind=0;static EnterKind=0;static FilesFormat=null;static FormatSeparator=0;static HtmlFormat=null;static LeaveKind=0;static OverKind=0;static RecordSeparator=0;static TextFormat=null;static UriListFormat=null;static ParseFormats(e){if(!e)return ae("System.String[]",wv);let n=he("System.Collections.Generic.List<System.String>|System.Collections.Generic.IReadOnlyList<System.String>",null),r=Bt(fe("System.StringComparer"),"System.Collections.Generic.HashSet<System.String>",null,"$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),i=Ge(e,31,0);for(let o=0;o<s(i).length;o++){let a=U(i,o,!1);s(a).length&&q(r,a,"System.String")&&me(n,a)}return n}static FromEffectAllowed(e){switch(xr(e??"")){case"none":return 0;case"copy":return 1;case"copylink":return 5;case"copymove":return 3;case"link":return 4;case"linkmove":return 6;case"move":return 2;case"all":case"uninitialized":return t.AllEffects;default:return t.AllEffects}}static Sanitize(e,n){return e&n&t.AllEffects}static ToDropEffectName(e){return e&1?"copy":e&2?"move":e&4?"link":"none"}static ToModifiers(e){return e&31}static DecodeFormatOnly(e){let n=new Gi,r=t.ParseFormats(e),i=typeof s(r).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerable_601__string$GetEnumerator=="function"?r.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerable_601__string$GetEnumerator():le(r);{let o=null;try{for(;typeof s(i).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext=="function"?i.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext():ue(i);){let a=typeof s(i).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerator_601__string$get_Current=="function"?i.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerator_601__string$get_Current():ce(i);So(n.S3(),a,ae("System.Byte[]",gv),"System.String")}return n}catch(a){throw o=N(a),a}finally{(i??null)!==null&&(typeof i.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose=="function"?i.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose():se(i)),o!==null&&W(o)}}}static DecodeDrop(e,n,r,i,o){let a=new Gi;n&&a.Rc(n),r&&a.xDn(r);let l=t.ParseUriList(i);a.vDn(l);let c=t.ParseCustom(o),f=typeof s(c).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerable_601__System_2ECollections_2EGeneric_2EKeyValuePair_602_3Cstring_2Cstring_3E$GetEnumerator=="function"?c.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerable_601__System_2ECollections_2EGeneric_2EKeyValuePair_602_3Cstring_2Cstring_3E$GetEnumerator():le(c);{let u=null;try{for(;typeof s(f).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext=="function"?f.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext():ue(f);){let m=ce(f);switch(di(m)){case"text/plain":case"text/html":case"text/uri-list":case"Files":continue}So(a.S3(),di(m),Ko(Xo(),No(m)),"System.String")}return a}catch(m){throw u=N(m),m}finally{(f??null)!==null&&(typeof f.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose=="function"?f.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose():se(f)),u!==null&&W(u)}}}static ParseUriList(e){let n=g(()=>r,a=>{r=a}),r;if(!e)return ae("System.Uri[]",bv);let i=he("System.Collections.Generic.List<System.Uri>",null),o=Ge(e,10,0);for(let a=0;a<s(o).length;a++){let l=wt(U(o,a,!1));s(l).length&&l.charCodeAt(0)!==35&&Qa(l,1,n)&&!ke(pn(r),"file",5)&&me(i,r)}return i}static ParseCustom(e){let n,r,i=he("System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<System.String, System.String>>","System.Collections.Generic.KeyValuePair<System.String, System.String>");if(!e)return i;let o=Ge(e,10,0);for(let a=0;a<s(o).length;a++){let l=U(o,a,!1);if(!s(l).length)continue;let c=nn(l,31);if((c|0)>0){{let f=D(u=>A(u,"System.FormatException")!==null?0:-1);try{try{n=hn(Te(l,0,c)),r=hn(rn(l,c+1|0))}finally{C(f)}}catch(u){if(R(f,u)===0)continue;throw u}}s(n).length&&me(i,qo(n,r))}}return i}};b(new URL("./AwAUI/Browser/BrowserDragCodec.js",import.meta.url).href,[],[],[["[AwAUI.Browser]AwAUI.Browser.BrowserDragCodec",qe,[["AllEffects","AllEffects",!1]]]],["../Platform/DragDrop.js"],()=>{(()=>{try{je(new URL("./AwAUI/Browser/BrowserDragCodec.js",import.meta.url).href,"[AwAUI.Browser]AwAUI.Browser.BrowserDragCodec",()=>{qe.AllEffects=7})}catch(t){throw Qe("[AwAUI.Browser]AwAUI.Browser.BrowserDragCodec",t)}})()});function wv(t){return Ue(F(null,t,"System.String",null),["System.Collections.Generic.IReadOnlyList<System.String>"])}function gv(t){return F($(Uint8Array),t,"System.Byte",null)}function bv(t){return F(null,t,"System.Uri",null)}var Vn=class t extends Li{constructor(e){super(),w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserNativeViewHostManager","[AwAUI.Platform]AwAUI.Platform.NativeViewHostManager","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserNativeViewHostManager"),this._slots=an("System.Collections.Generic.Dictionary<System.Int32, [AwAUI.Browser]AwAUI.Browser.BrowserNativeViewSlot>","System.Collections.Generic.KeyValuePair<System.Int32, [AwAUI.Browser]AwAUI.Browser.BrowserNativeViewSlot>"),Li.prototype.le.call(this),this._window=e}PAt=!1;_slots=null;_window=null;BeginLayoutTransaction(){this.PAt=!0}EndLayoutTransaction(){if(this.PAt&&(this.PAt=!1,!!s(this._window).rXt())){let e=D(n=>{try{if((()=>{let r=A(n,"System.Exception");return r!==null&&A(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{Ks(s(this._window).GC())}finally{C(e)}}catch(n){if(R(e,n)!==0)throw n}}}HandleFocus(e,n){let r;de(s(this)._slots,e,g(()=>r,i=>{r=i}),null,"System.Int32")&&(n?s(r).wU()?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EINativeViewSlotEvents$OnNativeFocused():s(r).wU()?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EINativeViewSlotEvents$OnNativeBlurred())}};b(new URL("./AwAUI/Browser/BrowserNativeViewHost.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserNativeViewHostManager",Vn.prototype,null,[],!1]],[],[],["../Platform/NativeViewHost.js"],null);var Vt=class t{static FieldSeparator=0;static RecordSeparator=0;static Parse(e){let n=g(()=>i,u=>{i=u|0}),r=g(()=>o,u=>{o=u}),i,o,a,l,c=he("System.Collections.Generic.List<[AwAUI.Browser]AwAUI.Browser.BrowserStorageEntry>","[AwAUI.Browser]AwAUI.Browser.BrowserStorageEntry");if(!e)return c;let f=Ge(e,10,0);for(let u=0;u<s(f).length;u++){let m=U(f,u,!1);if(!s(m).length)continue;let p=Ge(m,31,0);if(s(p).length>=5&&ra(U(p,0,!1),7,oe("System.Globalization.CultureInfo|System.IFormatProvider"),n)&&(i|0)>0){let d=ia(U(p,2,!1),7,oe("System.Globalization.CultureInfo|System.IFormatProvider"),r)?o:-1n;{let y=D(S=>A(S,"System.FormatException")!==null?0:-1);try{try{a=hn(U(p,1,!1)),l=hn(U(p,3,!1))}finally{C(y)}}catch(S){if(R(y,S)===0)continue;throw S}}me(c,pt.ce(i,a,d,l,U(p,4,!1)==="1",U(p,4,!1)==="directory"))}}return c}static BuildAccept(e){let n=g(()=>r,o=>{r=h(o,r)}),r=new Yn;if((e??null)===null||!Vo(e.p$e()))return null;r.seen=Bt(Bo("System.StringComparer"),"System.Collections.Generic.HashSet<System.String>",null,"$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),r.builder=vr();let i=le(e.p$e());{let o=null;try{for(;typeof s(i).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext=="function"?i.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext():ue(i);){let a=ce(i);if((a??null)===null)continue;let l=s(a).gBt(),c=typeof s(l).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerable_601__string$GetEnumerator=="function"?l.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerable_601__string$GetEnumerator():le(l);{let m=null;try{for(;typeof s(c).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext=="function"?c.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext():ue(c);)t.sXt(typeof s(c).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerator_601__string$get_Current=="function"?c.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerator_601__string$get_Current():ce(c),n)}catch(p){throw m=N(p),p}finally{(c??null)!==null&&(typeof c.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose=="function"?c.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose():se(c)),m!==null&&W(m)}}let f=s(a).jIe(),u=typeof s(f).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerable_601__string$GetEnumerator=="function"?f.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerable_601__string$GetEnumerator():le(f);{let m=null;try{for(;typeof s(u).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext=="function"?u.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext():ue(u);){let p=typeof s(u).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerator_601__string$get_Current=="function"?u.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerator_601__string$get_Current():ce(u);if(!st(p)){let d=br(p,"*.",4)?rn(p,1):p;s(d).length>1&&d.charCodeAt(0)===46&&!bi(d,42)&&!bi(d,63)&&t.sXt(d,n)}}}catch(p){throw m=N(p),p}finally{(u??null)!==null&&(typeof u.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose=="function"?u.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose():se(u)),m!==null&&W(m)}}}}catch(a){throw o=N(a),a}finally{(i??null)!==null&&(typeof i.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose=="function"?i.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose():se(i)),o!==null&&W(o)}}return(Ai(r.builder)|0)<=0?null:Ke(r.builder)}static sXt(e,n){!st(e)&&q(n.get().seen,e,"System.String")&&((Ai(n.get().builder)|0)>0&&H(n.get().builder,44),x(n.get().builder,e))}},Yn=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserStorageCodec/<>c__DisplayClass3_0","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.BrowserStorageCodec/<>c__DisplayClass3_0")}builder=null;seen=null;static ue(e,n){return n??=new t,n.builder=e.builder,n.seen=e.seen,n}},pt=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserStorageEntry","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.BrowserStorageEntry")}YH=0;Dye=!1;qt=null;$backing$Size=0n;$i=null;Bye=!1;static ue(e,n){return n??=new t,n.YH=e.YH,n.Dye=e.Dye,n.qt=e.qt,n.$backing$Size=e.$backing$Size,n.$i=e.$i,n.Bye=e.Bye,n}$fieldsEqual(e){return!(!v(this.YH,e.YH,"System.Int32")||!v(this.qt,e.qt,"System.String")||!v(this.$backing$Size,e.$backing$Size,"System.Int64")||!v(this.$i,e.$i,"System.String")||!v(this.Bye,e.Bye,"System.Boolean")||!v(this.Dye,e.Dye,"System.Boolean"))}$hashCode(){return K(this.YH,"System.Int32")}static ce(e,n,r,i,o,a){let l=new t;return l.le(e,n,r,i,o,a),l}le(e,n,r,i,o,a){this.YH=e|0,this.qt=n??"",this.$backing$Size=r,this.$i=i??"",this.Bye=!!o,this.Dye=!!a}GC(){return this.YH}Je(){return this.qt}Ht(){return this.$backing$Size}bt(){return this.$i}PIs(){return this.Bye}lXt(){return this.Dye}};b(new URL("./AwAUI/Browser/BrowserStorageCodec.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserStorageCodec/<>c__DisplayClass3_0",Yn.prototype,Yn.ue,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserStorageEntry",pt.prototype,pt.ue,["$backing$Size"],!1]],[],[],[],null);var Kn=class t extends Ti{constructor(e){super(),w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserStorageFile","[AwAUI.Platform]AwAUI.Platform.StorageFile","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserStorageFile"),Ti.prototype.le.call(this),this._handle=e.get().GC()|0,this.bC=e.get().Je();let n=st(e.get().bt())?null:e.get().bt();this.Xde=n,this.nq=!!e.get().PIs(),this._size=e.get().Ht()}Xde=null;_handle=0;bC=null;_size=0n;nq=!1;Je(){return this.bC}JC(){return""}OpenWriteAsync(){if(this.nq)return Jt(Zt(new Yt(this._handle)),"System.Threading.Tasks.Task<System.IO.Stream>");throw I(["System.NotSupportedException","System.SystemException","System.Exception","System.Object"],"A file opened from an <input type=file> is read-only in the browser.",null,null)}$objectString(){return this.ToString()}},Vr=class t extends Pi{constructor(e){super(),w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserStorageFolder","[AwAUI.Platform]AwAUI.Platform.StorageFolder","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserStorageFolder",["entry"]);let n=h(e);this.entry=h(n,this.entry),Pi.prototype.le.call(this)}Ya=null;entry=new pt;Je(){return this.entry.Je()}JC(){return""}$objectString(){return this.ToString()}},nt=class t extends _i{constructor(){super(),w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserStorageProvider","[AwAUI.Platform]AwAUI.Platform.StorageProvider","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserStorageProvider"),_i.prototype.le.call(this)}static MaxFileBytes=0n;OpenFilesAsync(e){return Ee(function*(){if((e??null)===null)throw I(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"options");{let n=D(r=>{try{if((()=>{let i=A(r,"System.Exception");return i!==null&&A(i,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let r=Vt.BuildAccept(e),i=s(e).UBt(),o=J(ie(go(r,!!i),1));if(!ee(o)){let a=o;C(n);try{yield a}finally{Oe(n,n)}}return t.Parse(Z(o))}finally{C(n)}}catch(r){if(R(n,r)===0)return ae("[AwAUI.Platform]AwAUI.Platform.StorageFile[]",Io);throw r}}}.call(this),"System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<[AwAUI.Platform]AwAUI.Platform.StorageFile>>")}SaveFileAsync(e){return Ee(function*(){if((e??null)===null)throw I(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"options");let n=s(e).SBt();(n??null)===null&&(n="download");let r=n;s(e).ZIe()&&!tn(r,"."+(e.ZIe()??""),5)&&(r=(r??"")+"."+(s(e).ZIe()??""));{let i=D(o=>{try{if((()=>{let a=A(o,"System.Exception");return a!==null&&A(a,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let o=J(ie(bo(r),1));if(!ee(o)){let l=o;C(i);try{yield l}finally{Oe(i,i)}}let a=t.Parse(Z(o));return(L(a)|0)<=0?null:M(a,0)}finally{C(i)}}catch(o){if(R(i,o)===0)return null;throw o}}}.call(this),"System.Threading.Tasks.Task<[AwAUI.Platform]AwAUI.Platform.StorageFile>")}static Parse(e){let n=g(()=>r,l=>{r=h(l,r)}),r=new pt;if(!e)return ae("[AwAUI.Platform]AwAUI.Platform.StorageFile[]",Io);let i=Vt.Parse(e),o=yr(L(i),"System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.StorageFile>",null),a=le(i);{let l=null;try{for(;typeof s(a).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext=="function"?a.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext():ue(a);)r=h(ce(a),r),r.lXt()||me(o,new Kn(n));return o}catch(c){throw l=N(c),c}finally{(a??null)!==null&&(typeof a.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose=="function"?a.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose():se(a)),l!==null&&W(l)}}}static ReadDrop(e,n){let r=g(()=>i,c=>{i=h(c,i)}),i=new pt;if(!n)return;let o=he("System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.StorageFile>",null),a=he("System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.StorageFolder>",null),l=le(Vt.Parse(n));{let c=null;try{for(;typeof s(l).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext=="function"?l.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext():ue(l);)i=h(ce(l),i),i.lXt()?me(a,new Vr(h(i))):me(o,new Kn(r))}catch(f){throw c=N(f),f}finally{(l??null)!==null&&(typeof l.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose=="function"?l.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose():se(l)),c!==null&&W(c)}}s(e).DDn(o),e.BDn(a)}},Yr=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserStorageProvider/<OpenFilesAsync>d__1","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.BrowserStorageProvider/<OpenFilesAsync>d__1")}Cs=null;$builder=null;Wt=0;options=null;static ue(e,n){return n??=new t,n.Cs=e.Cs,n.$builder=e.$builder,n.Wt=e.Wt,n.options=e.options,n}$fieldsEqual(e){return!(!v(this.Wt,e.Wt,"System.Int32")||!v(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Collections.Generic.IReadOnlyList<[AwAUI.Platform]AwAUI.Platform.StorageFile>>")||!v(this.options,e.options,"[AwAUI.Platform]AwAUI.Platform.FilePickerOptions")||!v(this.Cs,e.Cs,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<System.String>"))}$hashCode(){return K(this.Wt,"System.Int32")}MoveNext(){let e,n,r=this.Wt;{let i=D(o=>1);try{try{if(r&&(this.options??null)===null)throw I(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"options");{let o=D(a=>{try{if((()=>{let l=A(a,"System.Exception");return l!==null&&A(l,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{if(r){let a=Vt.BuildAccept(this.options),l=s(this.options).UBt();if(n=J(ie(go(a,!!l),1)),!ee(n)){this.Wt=0,this.Cs=n,we(z(G(this,null,()=>this,c=>{h(c,this)}),"$builder",c=>G(c,"$builder",()=>c.get().$builder,f=>{c.get().$builder=f}),!0),g(()=>n,c=>{n=c}),this,c=>c.MoveNext());return}}else n=this.Cs,this.Cs=null,this.Wt=-1;e=nt.Parse(Z(n))}finally{C(o)}}catch(a){if(R(o,a)===0)e=ae("[AwAUI.Platform]AwAUI.Platform.StorageFile[]",Io);else throw a}}}finally{C(i)}}catch(o){if(R(i,o)===1){let l=o;this.Wt=-2,Ce(this.$builder,l);return}else throw o}}this.Wt=-2,$e(this.$builder,e)}},Kr=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserStorageProvider/<SaveFileAsync>d__2","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.BrowserStorageProvider/<SaveFileAsync>d__2")}Cs=null;$builder=null;Wt=0;options=null;static ue(e,n){return n??=new t,n.Cs=e.Cs,n.$builder=e.$builder,n.Wt=e.Wt,n.options=e.options,n}$fieldsEqual(e){return!(!v(this.Wt,e.Wt,"System.Int32")||!v(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncTaskMethodBuilder<[AwAUI.Platform]AwAUI.Platform.StorageFile>")||!v(this.options,e.options,"[AwAUI.Platform]AwAUI.Platform.FilePickerOptions")||!v(this.Cs,e.Cs,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<System.String>"))}$hashCode(){return K(this.Wt,"System.Int32")}MoveNext(){let e,n=null,r,i=this.Wt;{let o=D(a=>1);try{try{if(i){if((this.options??null)===null)throw I(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"options");n=s(this.options).SBt()??"download",s(this.options).ZIe()&&!tn(n,"."+(s(this.options).ZIe()??""),5)&&(n=(n??"")+"."+(s(this.options).ZIe()??""))}{let a=D(l=>{try{if((()=>{let c=A(l,"System.Exception");return c!==null&&A(c,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{if(i){if(r=J(ie(bo(n),1)),!ee(r)){this.Wt=0,this.Cs=r,we(z(G(this,null,()=>this,c=>{h(c,this)}),"$builder",c=>G(c,"$builder",()=>c.get().$builder,f=>{c.get().$builder=f}),!0),g(()=>r,c=>{r=c}),this,c=>c.MoveNext());return}}else r=this.Cs,this.Cs=null,this.Wt=-1;let l=nt.Parse(Z(r));e=(L(l)|0)<=0?null:M(l,0)}finally{C(a)}}catch(l){if(R(a,l)===0)e=null;else throw l}}}finally{C(o)}}catch(a){if(R(o,a)===1){let c=a;this.Wt=-2,Ce(this.$builder,c);return}else throw a}}this.Wt=-2,$e(this.$builder,e)}},Yt=class t extends Dn{constructor(e){super(),w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserWriteStream","System.IO.Stream","System.IDisposable","System.IAsyncDisposable","System.MarshalByRefObject","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserWriteStream"),this._buffer=Jo.b4e(),Dn.prototype.le.call(this),this._handle=e|0}_buffer=null;nHe=!1;er=!1;_handle=0;_position=0n;$7(){return 0}tq(){return 1}h8(){return(this.er|0)===0?1:0}Sn(){return s(this._buffer).Sn()}Nt(){return this._position}XW(e,n,r){throw I(["System.NotSupportedException","System.SystemException","System.Exception","System.Object"],"Specified method is not supported.",null,null)}Seek(e,n){let r;switch(n|0){case 0:r=e;break;case 1:r=BigInt.asIntN(64,this._position+e);break;case 2:r=BigInt.asIntN(64,s(this._buffer).Sn()+e);break;default:throw I(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"origin")}if(r<0n)throw I(["System.IO.IOException","System.SystemException","System.Exception","System.Object"],"Cannot seek before the beginning of the stream.",null,null);return this._position=r,r}SetLength(e){s(this._buffer).SetLength(e)}TP(e,n,r){if(this.er)throw s(on("BrowserWriteStream"));let i=this._buffer,o=this._position;s(i).vo(o),s(this._buffer).TP(e,n,r);let a=s(this._buffer).Nt();this._position=a}x6(e){e&&!this.er&&(this.er=!0,this.CommitAndReleaseAsync()),Dn.prototype.x6.call(this,e)}DisposeAsync(){return Ee(function*(){if(this.er){let e=J(Un(this._3C_3En__0(),1));ee(e)||(yield e),Z(e)}else{this.er=!0;try{let e=J(ie(this.CommitAsync(),1));ee(e)||(yield e),Z(e)}finally{s(this._buffer).x_();let e=J(Un(this._3C_3En__0(),1));ee(e)||(yield e),Z(e)}}}.call(this))}CommitAndReleaseAsync(){return Ee(function*(){{let e=null;try{{let n=D(r=>{try{if((()=>{let i=A(r,"System.Exception");return i!==null&&A(i,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let r=J(ie(this.CommitAsync(),1));if(!ee(r)){let i=r;C(n);try{yield i}finally{Oe(n,n)}}Z(r)}finally{C(n)}}catch(r){if(R(n,r)!==0)throw r}}}catch(n){throw e=N(n),n}finally{s(this._buffer).x_(),e!==null&&W(e)}}}.call(this))}CommitAsync(){return Ee(function*(){if(!s(this).nHe){s(this).nHe=!0;let e=s(this._buffer).GetBuffer(),n=Number(vi(s(this._buffer).Sn(),-2147483648n,2147483647n))|0,r=J(ie(xo(this._handle,e,n),1));if(ee(r)||(yield r),!Z(r))throw I(["System.IO.IOException","System.SystemException","System.Exception","System.Object"],"The browser rejected the save request.",null,null)}}.call(this))}_3C_3En__0(){return Dn.prototype.DisposeAsync.call(this)}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.x_()}},Xr=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserWriteStream/<CommitAndReleaseAsync>d__25","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.BrowserWriteStream/<CommitAndReleaseAsync>d__25")}Cs=null;$builder=null;ye=null;Wt=0;static ue(e,n){return n??=new t,n.Cs=e.Cs,n.$builder=e.$builder,n.ye=e.ye,n.Wt=e.Wt,n}$fieldsEqual(e){return!(!v(this.Wt,e.Wt,"System.Int32")||!v(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncTaskMethodBuilder")||!v(this.ye,e.ye,"[AwAUI.Browser]AwAUI.Browser.BrowserWriteStream")||!v(this.Cs,e.Cs,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter"))}$hashCode(){return K(this.Wt,"System.Int32")}MoveNext(){let e,n=this.Wt,r=this.ye;{let i=D(o=>2);try{try{{let o=null;try{{let a=D(l=>{try{if((()=>{let c=A(l,"System.Exception");return c!==null&&A(c,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{if(n){if(e=J(ie(Yt.prototype.CommitAsync.call(r),1)),!ee(e)){n=0,this.Wt=0,this.Cs=e,we(z(G(this,null,()=>this,l=>{h(l,this)}),"$builder",l=>G(l,"$builder",()=>l.get().$builder,c=>{l.get().$builder=c}),!0),g(()=>e,l=>{e=l}),this,l=>l.MoveNext());return}}else e=this.Cs,this.Cs=null,n=-1,this.Wt=-1;Z(e)}finally{C(a)}}catch(l){if(R(a,l)!==0)throw l}}}catch(a){throw o=N(a),a}finally{(n|0)<0&&s(s(r)._buffer).x_(),o!==null&&W(o)}}}finally{C(i)}}catch(o){if(R(i,o)===2){let l=o;this.Wt=-2,Ce(this.$builder,l);return}else throw o}}this.Wt=-2,wr(z(G(this,null,()=>this,i=>{h(i,this)}),"$builder",i=>G(i,"$builder",()=>i.get().$builder,o=>{i.get().$builder=o}),!0))}},$r=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserWriteStream/<CommitAsync>d__26","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.BrowserWriteStream/<CommitAsync>d__26")}Cs=null;$builder=null;ye=null;Wt=0;static ue(e,n){return n??=new t,n.Cs=e.Cs,n.$builder=e.$builder,n.ye=e.ye,n.Wt=e.Wt,n}$fieldsEqual(e){return!(!v(this.Wt,e.Wt,"System.Int32")||!v(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncTaskMethodBuilder")||!v(this.ye,e.ye,"[AwAUI.Browser]AwAUI.Browser.BrowserWriteStream")||!v(this.Cs,e.Cs,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<System.Boolean>"))}$hashCode(){return K(this.Wt,"System.Int32")}MoveNext(){let e,n=this.Wt,r=this.ye;{let i=D(o=>0);try{try{t:{e:{if(!n){e=this.Cs,this.Cs=null,this.Wt=-1;break e}if(!s(r).nHe){s(r).nHe=!0;let o=s(r._buffer).GetBuffer(),a=Number(vi(s(r._buffer).Sn(),-2147483648n,2147483647n))|0;if(e=J(ie(xo(r._handle,o,a),1)),!ee(e)){this.Wt=0,this.Cs=e,we(z(G(this,null,()=>this,l=>{h(l,this)}),"$builder",l=>G(l,"$builder",()=>l.get().$builder,c=>{l.get().$builder=c}),!0),g(()=>e,l=>{e=l}),this,l=>l.MoveNext());return}break e}break t}if(!Z(e))throw I(["System.IO.IOException","System.SystemException","System.Exception","System.Object"],"The browser rejected the save request.",null,null)}}finally{C(i)}}catch(o){if(R(i,o)===0){let l=o;this.Wt=-2,Ce(this.$builder,l);return}else throw o}}this.Wt=-2,wr(z(G(this,null,()=>this,i=>{h(i,this)}),"$builder",i=>G(i,"$builder",()=>i.get().$builder,o=>{i.get().$builder=o}),!0))}},Qr=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserWriteStream/<DisposeAsync>d__24","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.BrowserWriteStream/<DisposeAsync>d__24")}Cs=null;Mc=null;$builder=null;ye=null;Wt=0;_3C_3E7__wrap1=null;_3C_3E7__wrap2=0;static ue(e,n){return n??=new t,n.Cs=e.Cs,n.Mc=e.Mc,n.$builder=e.$builder,n.ye=e.ye,n.Wt=e.Wt,n._3C_3E7__wrap1=e._3C_3E7__wrap1,n._3C_3E7__wrap2=e._3C_3E7__wrap2,n}$fieldsEqual(e){return!(!v(this.Wt,e.Wt,"System.Int32")||!v(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder")||!v(this.ye,e.ye,"[AwAUI.Browser]AwAUI.Browser.BrowserWriteStream")||!v(this._3C_3E7__wrap1,e._3C_3E7__wrap1,"System.Object")||!v(this._3C_3E7__wrap2,e._3C_3E7__wrap2,"System.Int32")||!v(this.Cs,e.Cs,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter")||!v(this.Mc,e.Mc,"System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable/ConfiguredValueTaskAwaiter"))}$hashCode(){return K(this.Wt,"System.Int32")}MoveNext(){let e=g(()=>r,f=>{r=f}),n,r,i,o,a,l=this.Wt,c=this.ye;{let f=D(u=>1);try{try{t:{e:{r:{n:switch(l|0){case 0:break n;case 1:r=this.Mc,this.Mc=null,this.Wt=-1;break r;case 2:r=this.Mc,this.Mc=null,this.Wt=-1;break e;default:if(!s(c).er){s(c).er=!0,this._3C_3E7__wrap1=null,this._3C_3E7__wrap2=0;break n}if(i=Yt.prototype._3C_3En__0.call(c),o=Un(i,1),r=J(o),!ee(r)){this.Wt=2,this.Mc=r,we(z(G(this,null,()=>this,m=>{h(m,this)}),"$builder",m=>G(m,"$builder",()=>m.get().$builder,p=>{m.get().$builder=p}),!0),e,this,m=>m.MoveNext());return}break e}{let m=D(p=>0);try{try{if(l){if(n=J(ie(Yt.prototype.CommitAsync.call(c),1)),!ee(n)){this.Wt=0,this.Cs=n,we(z(G(this,null,()=>this,p=>{h(p,this)}),"$builder",p=>G(p,"$builder",()=>p.get().$builder,d=>{p.get().$builder=d}),!0),g(()=>n,p=>{n=p}),this,p=>p.MoveNext());return}}else n=this.Cs,this.Cs=null,this.Wt=-1;Z(n)}finally{C(m)}}catch(p){if(R(m,p)===0)this._3C_3E7__wrap1=p;else throw p}}if(s(s(c)._buffer).x_(),i=c._3C_3En__0(),o=Un(i,1),r=J(o),!ee(r)){this.Wt=1,this.Mc=r,we(z(G(this,null,()=>this,m=>{h(m,this)}),"$builder",m=>G(m,"$builder",()=>m.get().$builder,p=>{m.get().$builder=p}),!0),e,this,m=>m.MoveNext());return}}Z(r);let u=this._3C_3E7__wrap1;(u??null)!==null&&fa(ua(A(u,"System.Exception")??(a=u,(()=>{throw a})()))),this._3C_3E7__wrap1=null;break t}Z(r)}}finally{C(f)}}catch(u){if(R(f,u)===1){let p=u;this.Wt=-2,Ce(this.$builder,p);return}else throw u}}this.Wt=-2,wr(z(G(this,null,()=>this,f=>{h(f,this)}),"$builder",f=>G(f,"$builder",()=>f.get().$builder,u=>{f.get().$builder=u}),!0))}};b(new URL("./AwAUI/Browser/BrowserStorageProvider.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserStorageFile",Kn.prototype,null,["_size"],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserStorageFolder",Vr.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserStorageProvider",nt.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserStorageProvider/<OpenFilesAsync>d__1",Yr.prototype,Yr.ue,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserStorageProvider/<SaveFileAsync>d__2",Kr.prototype,Kr.ue,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserWriteStream",Yt.prototype,null,["_position"],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserWriteStream/<CommitAndReleaseAsync>d__25",Xr.prototype,Xr.ue,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserWriteStream/<CommitAsync>d__26",$r.prototype,$r.ue,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserWriteStream/<DisposeAsync>d__24",Qr.prototype,Qr.ue,[],!1]],[],[],["../Platform/StorageProvider%241.js","../Platform/StorageProvider.js","./BrowserStorageCodec.js"],null);function Io(t){return F(null,t,"[AwAUI.Platform]AwAUI.Platform.StorageFile",null)}var Xn=class t extends kt{constructor(){super(),w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard","[AwAUI.Platform]AwAUI.Platform.Clipboard","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserClipboard"),kt.prototype.le.call(this)}static MaxImagePixels=0n;LIs=null;Pasted=null;EBt(){return Ee(function*(){{let e=D(n=>{try{if((()=>{let r=A(n,"System.Exception");return r!==null&&A(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let n=J(ie(vo(),1));if(!ee(n)){let i=n;C(e);try{yield i}finally{Oe(e,e)}}let r=Z(n);return r?kt.LimitLength(r,16777216):null}finally{C(e)}}catch(n){if(R(e,n)===0)return null;throw n}}}.call(this),"System.Threading.Tasks.Task<System.String>")}oD(e){return Ee(function*(){if((e??null)===null)throw I(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"text");{let n=D(r=>{try{if((()=>{let i=A(r,"System.Exception");return i!==null&&A(i,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let r=J(ie(wo(kt.LimitLength(e,16777216)),1));if(!ee(r)){let i=r;C(n);try{yield i}finally{Oe(n,n)}}return!!Z(r)}finally{C(n)}}catch(r){if(R(n,r)===0)return!1;throw r}}}.call(this),"System.Threading.Tasks.Task<System.Boolean>")}_Is(){return this.LIs}RaisePasted(e,n){let r=this.Pasted;return(r??null)===null?0:(r(e,n),1)}},Jr=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard/<GetTextAsync>d__3","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.BrowserClipboard/<GetTextAsync>d__3")}Cs=null;$builder=null;Wt=0;static ue(e,n){return n??=new t,n.Cs=e.Cs,n.$builder=e.$builder,n.Wt=e.Wt,n}$fieldsEqual(e){return!(!v(this.Wt,e.Wt,"System.Int32")||!v(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.String>")||!v(this.Cs,e.Cs,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<System.String>"))}$hashCode(){return K(this.Wt,"System.Int32")}MoveNext(){let e,n,r=this.Wt;{let i=D(o=>1);try{try{{let o=D(a=>{try{if((()=>{let l=A(a,"System.Exception");return l!==null&&A(l,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{if(r){if(n=J(ie(vo(),1)),!ee(n)){this.Wt=0,this.Cs=n,we(z(G(this,null,()=>this,l=>{h(l,this)}),"$builder",l=>G(l,"$builder",()=>l.get().$builder,c=>{l.get().$builder=c}),!0),g(()=>n,l=>{n=l}),this,l=>l.MoveNext());return}}else n=this.Cs,this.Cs=null,this.Wt=-1;let a=Z(n);e=a?kt.LimitLength(a,16777216):null}finally{C(o)}}catch(a){if(R(o,a)===0)e=null;else throw a}}}finally{C(i)}}catch(o){if(R(i,o)===1){let l=o;this.Wt=-2,Ce(this.$builder,l);return}else throw o}}this.Wt=-2,$e(this.$builder,e)}},Zr=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard/<SetTextAsync>d__4","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.BrowserClipboard/<SetTextAsync>d__4")}Cs=null;$builder=null;Wt=0;text=null;static ue(e,n){return n??=new t,n.Cs=e.Cs,n.$builder=e.$builder,n.Wt=e.Wt,n.text=e.text,n}$fieldsEqual(e){return!(!v(this.Wt,e.Wt,"System.Int32")||!v(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Boolean>")||!v(this.text,e.text,"System.String")||!v(this.Cs,e.Cs,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<System.Boolean>"))}$hashCode(){return K(this.Wt,"System.Int32")}MoveNext(){let e,n,r=this.Wt;{let i=D(o=>1);try{try{if(r&&(this.text??null)===null)throw I(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"text");{let o=D(a=>{try{if((()=>{let l=A(a,"System.Exception");return l!==null&&A(l,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{if(r){if(n=J(ie(wo(kt.LimitLength(this.text,16777216)),1)),!ee(n)){this.Wt=0,this.Cs=n,we(z(G(this,null,()=>this,a=>{h(a,this)}),"$builder",a=>G(a,"$builder",()=>a.get().$builder,l=>{a.get().$builder=l}),!0),g(()=>n,a=>{n=a}),this,a=>a.MoveNext());return}}else n=this.Cs,this.Cs=null,this.Wt=-1;e=Z(n)}finally{C(o)}}catch(a){if(R(o,a)===0)e=0;else throw a}}}finally{C(i)}}catch(o){if(R(i,o)===1){let l=o;this.Wt=-2,Ce(this.$builder,l);return}else throw o}}this.Wt=-2,$e(z(G(this,null,()=>this,i=>{h(i,this)}),"$builder",i=>G(i,"$builder",()=>i.get().$builder,o=>{i.get().$builder=o}),!0),!!e)}},$n=class t extends ki{constructor(e,n){super(),w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserTextInput","[AwAUI.Platform]AwAUI.Platform.TextInputMethod","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserTextInput"),ki.prototype.le.call(this),this._owner=e,this.MAt=n}CompositionChanged=null;iV=!1;_owner=null;MAt=null;Mje(){return 1}OnClientChanged(e,n){s(this.MAt).HI()&&this.ResetComposition(),(n??null)===null&&this.iV&&this.Hide()}NotifyStateChanged(){let e=this.VO();(e??null)!==null&&this.SetCaretRect(h(e.K5e()))}ResetComposition(){s(this._owner).wT()||(Os(s(this._owner).GC()),s(this.MAt).Reset())}Show(){s(this._owner).wT()||(this.iV=!0,po(s(this._owner).GC(),!0),ks(s(this._owner).GC()))}Hide(){s(this._owner).wT()||(this.iV=!1,po(s(this._owner).GC(),!1))}SetCaretRect(e){if(!s(this._owner).wT()){let n=s(this._owner).GC(),r=e.we(),i=e.Ue(),o=e.ge(),a=e.fe();Ms(n,r,i,o,a)}}OnComposition(e){let n,r;(o=>{try{return r=Uo(this.CompositionChanged,!1,!1,!1,o),n=h(e.get()),s(r)(xe.ws(n))}catch(a){if(a===o)return null;throw a}})({});let i=this.VO();if((i??null)!==null)switch(e.get().Ze()|0){case 1:{let o=e.get().un(),a=ut.ce(e.get().Hp(),e.get().zy());i.q5e(o,a);break}case 2:if(!s(e.get().un()).length){let a=new ut;i.q5e("",a)}}}};b(new URL("./AwAUI/Browser/BrowserTextInput.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard",Xn.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard/<GetTextAsync>d__3",Jr.prototype,Jr.ue,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard/<SetTextAsync>d__4",Zr.prototype,Zr.ue,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserTextInput",$n.prototype,null,[],!1]],[],[],["../Platform/Clipboard.js","../Platform/TextInput.js","./TextComposition.js"],null);var ei=class{static ComputePwaTitleBarInsets(e,n,r,i,o,a){if(!e||o<=0||a<=0||n<=0)return Ae.zs();let l=globalThis.Math.fround(V.$t(0,r)),c=globalThis.Math.fround(V.$t(0,i+a)),f=globalThis.Math.fround(V.$t(0,n-(r+o)));return Ae.q_e(l,c,f,0)}};b(new URL("./AwAUI/Browser/BrowserWindowChromeLogic.js",import.meta.url).href,[],[],[],["../Platform/WindowLifecycle.js"],null);var Ne=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.CanvasMetrics","System.IEquatable<[AwAUI.Browser]AwAUI.Browser.CanvasMetrics>","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.CanvasMetrics")}static MaxLogicalDimension=0;static MaxPixelArea=0n;static MaxPixelDimension=0;static MaxScale=0;static MinScale=0;xye=new En;vye=new _e;$backing$Scale=0;static ue(e,n){return n??=new t,n.xye=h(e.xye,n.xye),n.vye=h(e.vye,n.vye),n.$backing$Scale=e.$backing$Scale,n}static ce(e,n,r){let i=new t;return i.le(e,n,r),i}le(e,n,r){this.xye=h(e,this.xye),this.$backing$Scale=n,this.vye=h(r,this.vye)}A5(){return h(this.xye)}Ma(){return this.$backing$Scale}cH(){return h(this.vye)}static Compute(e,n,r,i,o){let a,l,c=X.Sanitize(r,.25,8,1),f=X.Sanitize(e,0,1e6,0),u=X.Sanitize(n,0,1e6,0);if(globalThis.Math.fround(f)<=0&&(f=0),globalThis.Math.fround(u)<=0&&(u=0),X.IsFinite(i)&&X.IsFinite(o)&&f>0&&u>0&&t.Agrees(i,f*c)&&t.Agrees(o,u*c)?(a=V.cI(i),l=V.cI(o)):(a=V.cI(f*c),l=V.cI(u*c)),f>0&&a<1&&(a=1),u>0&&l<1&&(l=1),f<=0||u<=0)return t.ce(En.ce(globalThis.Math.fround(f),globalThis.Math.fround(u)),c,_e.ce(0,0));let m=1;if(a>16384&&(m=V.Ks(m,16384/a)),l>16384&&(m=V.Ks(m,16384/l)),a*l*m*m>33554432&&(m=V.Ks(m,globalThis.Math.sqrt(33554432/(a*l)))),m<1){let p=a*m;a=V.$t(1,globalThis.Math.floor(p));let d=l*m;l=V.$t(1,globalThis.Math.floor(d)),c*=m}return t.ce(En.ce(globalThis.Math.fround(f),globalThis.Math.fround(u)),c,_e.ce(globalThis.Math.min(globalThis.Math.max(a,-2147483648),2147483647)|0,globalThis.Math.min(globalThis.Math.max(l,-2147483648),2147483647)|0))}static Agrees(e,n){if(e>=1){let r=e-n;return globalThis.Math.abs(r)<=V.$t(2,n*.01)?1:0}else return 0}Kzt(e){return En.op_Equality(this.A5(),e.A5())&&ta(this.Ma(),e.Ma())?_e.op_Equality(this.cH(),e.cH()):0}Equals(e){let n=new t,r=A(e,"[AwAUI.Browser]AwAUI.Browser.CanvasMetrics");return r!==null&&(n=Y(r,"[AwAUI.Browser]AwAUI.Browser.CanvasMetrics",!0),1)?this.Kzt(h(n)):0}GetHashCode(){let n=this.A5().GetHashCode(),r=this.Ma(),i=Po(r),o=this.cH();return It.wIs(n,i,o.GetHashCode())}static op_Equality(e,n){return e.Kzt(h(n))}ToString(){let e=F(null,3,"System.Object",[ct("[AwAUI.Foundation]AwAUI.Size",this.A5(),!0),ct("System.Double",this.Ma(),!0),ct("[AwAUI.Foundation]AwAUI.PixelSize",this.cH(),!0)]);return ko.Invariant(Oo.Create("{0} @{1} → {2}",e))}$hashCode(){return this.GetHashCode()}$objectEquals(e){return this.Equals(e)}$objectString(){return this.ToString()}xt(e){return this.Equals(e)}ze(){return this.GetHashCode()}};b(new URL("./AwAUI/Browser/CanvasMetrics.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.CanvasMetrics",Ne.prototype,Ne.ue,[],!1]],[],[],["../HashCodeCompat.js","../Pixels.js","../Size.js","./DomProtocol.js"],null);var ti=class{static Copy(e){let n=Lt(s(e).ge(),4),r=F($(Uint8Array),Lt(n,e.fe()),"System.Byte",null);for(let i=0;i<(s(e).fe()|0);i++)fr(s(e).GetRow(i),Xt(r,Math.imul(i,n),n,null));return r}};var Qn=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.FrameScheduler","System.Object"],t.prototype,null,"AwAUI.Browser.FrameScheduler"),this.Rye=-1/0,this.Lh=!0}AXt=!1;$backing$CallbacksReceived=0n;uXt=!1;cXt=!1;$backing$FramesDelivered=0n;Lh=!1;Rye=0;mXt(){return this.cXt}LAt(e){this.cXt=!!e}_At(){return this.AXt}sHe(e){this.AXt=!!e}EU(){return this.Lh}WIs(e){this.Lh=!!e}c8(){return this.uXt}jIs(e){this.uXt=!!e}ZIs(){return this.$backing$CallbacksReceived}YIs(e){this.$backing$CallbacksReceived=e}OIs(){return this.$backing$FramesDelivered}HIs(e){this.$backing$FramesDelivered=e}Request(){return this.LAt(1),this.TrySchedule()}OnAnimationFrame(e,n){return this.YIs(BigInt.asIntN(64,this.ZIs()+1n)),this.sHe(0),n.set(at.Zero),this.c8()||!this.EU()||!this.mXt()?0:(this.LAt(0),X.IsFinite(e)||(e=this.Rye>0?this.Rye:0),e<this.Rye&&(e=this.Rye),this.Rye=e,n.set(X.ToTimeSpan(e)),this.HIs(BigInt.asIntN(64,this.OIs()+1n)),1)}SetVisible(e){return(e|0)===(this.EU()|0)?0:(this.WIs(e),e?this.TrySchedule()?1:0:this._At()?(this.sHe(0),2):0)}Close(){this.jIs(1),this.LAt(0);let e=this._At();return this.sHe(0),e}TrySchedule(){return this.c8()||!this.EU()||this._At()||!this.mXt()?0:(this.sHe(1),1)}};b(new URL("./AwAUI/Browser/FrameScheduler.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.FrameScheduler",Qn.prototype,null,["$backing$CallbacksReceived","$backing$FramesDelivered"],!1]],[],[],["./DomProtocol.js"],null);var ni=class{static ToCss(e){switch(e|0){case 1:return"text";case 2:return"pointer";case 3:return"crosshair";case 4:return"ew-resize";case 5:return"ns-resize";case 9:return"nwse-resize";case 10:return"nesw-resize";case 6:return"wait";case 7:return"not-allowed";case 8:return"none";case 11:return"move";default:return"default"}}},ri=class t{static UnpremultiplyRgba(e,n){if((be(n)|0)<(be(e)|0))throw I(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Destination is too small.",null,"destination");let r=be(e)&-4;for(let i=0;i<r;i=i+4|0){let o=te(e,i+3|0).get();switch(o|0){case 255:{let a=te(n,i),l=te(e,i).get();a.set(l|0);let c=te(n,i+1|0),f=te(e,i+1|0).get();c.set(f|0);let u=te(n,i+2|0),m=te(e,i+2|0).get();u.set(m|0),te(n,i+3|0).set(255);break}case 0:te(n,i).set(0),te(n,i+1|0).set(0),te(n,i+2|0).set(0),te(n,i+3|0).set(0);break;default:{let a=o>>1,l=te(n,i),c=t.Unpremultiply(te(e,i).get(),o,a);l.set(c);let f=te(n,i+1|0),u=t.Unpremultiply(te(e,i+1|0).get(),o,a);f.set(u);let m=te(n,i+2|0),p=t.Unpremultiply(te(e,i+2|0).get(),o,a);m.set(p),te(n,i+3|0).set(o|0)}}}}static Unpremultiply(e,n,r){let i=ea(e*255+r|0,n);return i<=255?i&255:255}};var xn=class{static FirstLocaleHint(e){return(e??null)===null||((typeof e.Ft=="function"?e.Ft():L(e))|0)<=0||st(typeof e.hn=="function"?e.hn(0):M(e,0))?null:typeof e.hn=="function"?e.hn(0):M(e,0)}static InputModeFor(e){if(e.get().rC())switch(e.get().rC()|0){case 1:return"none";case 3:return"decimal";case 4:return"numeric";case 5:return"tel";case 6:return"search";case 7:return"email";case 8:return"url";default:return"text"}if(e.get().Ptt())return"text";switch(e.get().Z5e()|0){case 2:return"numeric";case 3:return"email";case 4:return"url";case 5:return"search";case 6:return"tel";default:return"text"}}static EnterKeyHintFor(e){switch(e.get().Ltt()|0){case 1:return"done";case 2:return"go";case 3:return"next";case 4:return"previous";case 5:return"enter";case 6:return"search";case 7:return"send";default:return null}}};var Jn=class t extends Se{constructor(e,n,r,i,o){super(),w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserWindow","[AwAUI.Browser]AwAUI.Browser.ITextInputSink","[AwAUI.Graphics]AwAUI.Graphics.IWebCanvasSurface","[AwAUI.Platform]AwAUI.Platform.WindowImpl","System.IDisposable","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserWindow",["_metrics","_safeArea","_titleBarColor","_titleBarInsets"]),this.Mye=new Qn,this._lastPreciseWheelMs=-1/0,this.Zge="default",this.eBe=!0,Se.prototype.le.call(this),this.wg=e,this.YH=n|0,this.JIs=r,this.YI=i;let a=o.get().Bp();this._metrics=h(a,this._metrics),this.lHe=!!o.get().lw();let l=this.Mye,c=o.get().EU();s(l).SetVisible(c),this.Nl=new ii(this),this.nV=new wn(this),this.hh=new $n(this,this.nV);let f=this.hh,u=Kt(this,Zs,"[AwAUI.Browser]AwAUI.Browser.BrowserWindow::<.ctor>b__20_0|32/0/1/void<[AwAUI.Platform]AwAUI.Platform.ITextInputClient>|","System.Action<[AwAUI.Platform]AwAUI.Platform.ITextInputClient>",2,1);s(f).add_ClientChanged(u);{let m=D(p=>{try{if((()=>{let d=A(p,"System.Exception");return d!==null&&A(d,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{this.eBe=!!Cs();let p=Es()?3:0;this.tBe=p;let d=this.ReadSafeArea();this._safeArea=h(d,this._safeArea);let y=t.ReadPwaTitleBarInsets();this._titleBarInsets=h(y,this._titleBarInsets)}finally{C(m)}}catch(p){if(R(m,p)===0){this.eBe=!0,this.tBe=0;let y=Ae.zs();this._safeArea=h(y,this._safeArea);let S=Ae.zs();this._titleBarInsets=h(S,this._titleBarInsets)}else throw p}}}JIs=null;KIs=null;YH=0;qIs=0;$backing$PresentCount=0n;dXt=0;$he=null;hXt=!1;eBe=!1;lHe=!1;Ng=!1;nV=null;Zge=null;_0=!1;_lastPreciseWheelMs=0;gXt=0;_metrics=new Ne;WAt=null;YI=null;wg=null;_safeArea=new Ae;Mye=null;jAt=0;Nl=null;hh=null;_theme=0;_titleBarColor=null;_titleBarInsets=new Ae;tBe=0;GC(){return s(this).YH}rXt(){return this.Ng?0:this.GC()}rk(){return this.Nl}A5(){return this._metrics.A5()}Bae(){return this._metrics.Ma()}pM(){return s(this).hh}jy(){return s(this.wg).jy()}Tae(){return s(this.wg).Tae()}ek(){return s(this.wg).ek()}Bje(){if(!this.hXt){this.hXt=!0;let e=jn.TryCreate(this.GC());this.$he=e}return this.$he}GZn(){return this.tBe}zst(){return h(this._safeArea)}hS(){return 393216|(this.lHe?512:0)|(Ae.op_Inequality(h(this._titleBarInsets),Ae.zs())?32768:0)}wT(){return this.Ng}pXt(e){s(this).KIs=e}$Is(e){this.qIs=e}eds(){return this.dXt}tds(e){this.dXt=e}nds(){return this.$backing$PresentCount}sds(e){this.$backing$PresentCount=e}Show(){}Close(){if(!this.Ng){let e=this.wU();if((e??null)!==null&&(e.LZn()|0)===0)return;this.Ng=!0,s(this.Mye).Close()&&fo(this.GC()),s(this.nV).Reset();let n=this.$he;(n??null)===null||n.Dispose();let r=this.GC(),i=s(this.YI).lds();bs(r,!!i),s(this.wg).Remove(this),this.wU()?._Zn(),s(this.Nl).Dispose()}}SetCursor(e){if(!this.Ng){let n=ni.ToCss(e);(n??null)!==(this.Zge??null)&&(this.Zge=n,Ss(this.GC(),n))}}RequestFrame(){if(!this.Ng)if(s(s(this.wg).Kl()).xn())s(this.Mye).Request()&&Wr(this.GC());else{let e=s(this.wg).Kl(),n=Kt(this,el,"[AwAUI.Platform]AwAUI.Platform.WindowImpl::RequestFrame|32/0/0/void|","System.Action",1,0);s(e).Ol(n)}}GetFeature(){let e=A(this,"[AwAUI.Graphics]AwAUI.Graphics.IFramebufferSurface");if(e!==null)return e;let n=A(t.prototype.pM.call(this),"[AwAUI.Graphics]AwAUI.Graphics.IFramebufferSurface");return n!==null?n:null}ads(){let e=A(this,"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareLcdTextSurface");if(e!==null)return e;let n=A(t.prototype.pM.call(this),"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareLcdTextSurface");return n!==null?n:null}ids(){let e=A(this,"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareRasterTimingSink");if(e!==null)return e;let n=A(t.prototype.pM.call(this),"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareRasterTimingSink");return n!==null?n:null}rds(){let e=A(this,"[AwAUI.Graphics]AwAUI.Graphics.IWebCanvasSurface");if(e!==null)return e;let n=A(t.prototype.pM.call(this),"[AwAUI.Graphics]AwAUI.Graphics.IWebCanvasSurface");return n!==null?n:null}bkn(){let e=A(this,"[AwAUI.Platform]AwAUI.Platform.DragSource");if(e!==null)return e;let n=A(t.prototype.pM.call(this),"[AwAUI.Platform]AwAUI.Platform.DragSource");return n!==null?n:null}eZn(){let e=A(this,"[AwAUI.Platform]AwAUI.Platform.IAppearancePreference");return e!==null?e:A(t.prototype.pM.call(this),"[AwAUI.Platform]AwAUI.Platform.IAppearancePreference")??Y(A(s(this.wg).ZAt(),"[AwAUI.Platform]AwAUI.Platform.IAppearancePreference"),"[AwAUI.Platform]AwAUI.Platform.IAppearancePreference",!1)}tkn(){let e=A(this,"[AwAUI.Platform]AwAUI.Platform.IPlatformClock");if(e!==null)return e;let n=A(t.prototype.pM.call(this),"[AwAUI.Platform]AwAUI.Platform.IPlatformClock");return n!==null?n:null}zLt(){let e=A(this,"[AwAUI.Platform]AwAUI.Platform.IReducedMotionPreference");return e!==null?e:A(t.prototype.pM.call(this),"[AwAUI.Platform]AwAUI.Platform.IReducedMotionPreference")??Y(A(s(this.wg).ZAt(),"[AwAUI.Platform]AwAUI.Platform.IReducedMotionPreference"),"[AwAUI.Platform]AwAUI.Platform.IReducedMotionPreference",!1)}EGn(){let e=A(this,"[AwAUI.Platform]AwAUI.Platform.Launcher");if(e!==null)return e;let n=A(t.prototype.pM.call(this),"[AwAUI.Platform]AwAUI.Platform.Launcher");return n!==null?n:null}fZn(){let e=A(this,"[AwAUI.Platform]AwAUI.Platform.NativeViewHostManager");if(e!==null)return e;let n=A(t.prototype.pM.call(this),"[AwAUI.Platform]AwAUI.Platform.NativeViewHostManager");if(n!==null)return n;if(!this.Ng){let r=this.WAt;if((r??null)===null){let i=new Vn(this);this.WAt=i,r=i}return Y(A(r,"[AwAUI.Platform]AwAUI.Platform.NativeViewHostManager"),"[AwAUI.Platform]AwAUI.Platform.NativeViewHostManager",!1)}return null}xGn(){let e=A(this,"[AwAUI.Platform]AwAUI.Platform.StorageProvider");if(e!==null)return e;let n=A(t.prototype.pM.call(this),"[AwAUI.Platform]AwAUI.Platform.StorageProvider");return n!==null?n:null}HandleNativeViewFocus(e,n){s(this).Ng||s(this).WAt?.HandleFocus(e,n)}VO(){return s(t.prototype.pM.call(this)).VO()}EnsureSoftwarePresentation(){let e;if(!this.jAt){{let n=D(r=>{try{if((()=>{let i=A(r,"System.Exception");return i!==null&&A(i,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let r=this.GC(),i=this.lHe;e=Is(r,!!i)}finally{C(n)}}catch(r){if(R(n,r)===0)e=0;else throw r}}this.jAt=e?1:-1}return(this.jAt|0)>0?1:0}Present(e){let n;if(!this.Ng&&!(s(this.YI).yXt()&&!this.EnsureSoftwarePresentation())){let r=e;this.lHe&&(r=s(this.Nl).Unpremultiplied(e));let i=this.GC(),o=ti.Copy(r),a=s(r).ge(),l=s(r).fe();this.$Is(n=xs(i,o,a,l)),this.tds(this.eds()+n),this.sds(BigInt.asIntN(64,this.nds()+1n))}}HandleAnimationFrame(e){let n=new at;s(s(this).Mye).OnAnimationFrame(e,g(()=>n,r=>{n=h(r,n)}))&&Se.prototype.wU.call(this)?.WZn(h(n))}HandleResize(e,n,r,i,o){let a=new Ne;if(!s(this).Ng&&(t.prototype.RefreshSafeArea.call(this),a=h(Ne.Compute(e,n,r,i,o),a),!Ne.op_Equality(h(a),h(s(this)._metrics)))){let l=h(a);Ir(s(this),"_metrics",l),this.wU()?.jZn(a.A5(),a.Ma()),this.RequestFrame()}}HandlePointer(e){let n=g(()=>r,i=>{r=h(i,r)}),r=new Mt;!s(this).Ng&&bn.TryTranslate(e,h(this.A5()),n)&&Se.prototype.wU.call(this)?.Djt(n)}HandleWheel(e){let n=new Mt;s(this).Ng||(n=h(bn.XIs(e,h(s(this).A5()),z(this,"_lastPreciseWheelMs",xv)),n),this.wU()?.Djt(g(()=>n,r=>{n=h(r,n)})))}HandleGesture(e){let n=new Ot;s(this).Ng||(n=h(bn.TranslateGesture(e,h(s(this).A5())),n),A(this.wU(),"[AwAUI.Platform]AwAUI.Platform.IWindowGestureEvents")?.ZZn(g(()=>n,r=>{n=h(r,n)})))}HandleDrag(e,n,r,i,o,a,l,c,f,u,m){let p,d;if(s(this).Ng)return"none";let y=A(Se.prototype.wU.call(this),"[AwAUI.Platform]AwAUI.Platform.IWindowDragDropEvents");if(y===null)return"none";switch(e|0){case 2:return y.FZn(),"none";case 3:p=qe.DecodeDrop(a,l,c,f,u);break;default:p=qe.DecodeFormatOnly(a)}(e|0)===3&&nt.ReadDrop(p,m);let S=qe.FromEffectAllowed(i),E=new Ua(p,dr.ce(globalThis.Math.fround(n),globalThis.Math.fround(r)),S,qe.ToModifiers(o));switch(e|0){case 0:d=y.NZn(E);break;case 1:d=y.MZn(E);break;case 3:d=y.PZn(E);break;default:d=0}return qe.ToDropEffectName(qe.Sanitize(d,S))}HandleKey(e,n,r,i,o,a,l,c){let f=new cn;if(s(this).Ng)return 0;let u=ve.ToPhysicalKey(n),m=ve.ToModifiers(o),p=ve.ToLogicalKey(r);if(gn.ShouldForward(l,i)){t.prototype.pXt.call(this,p);{let d=null;try{let y=Se.prototype.wU.call(this);(y??null)!==null&&(f=h(cn.P$e(e?0:1,u,ve.ToKeyModifiers(o,p),a&e,i,X.ToTimeSpan(c),p),f),y.Kat(g(()=>f,S=>{f=h(S,f)})))}catch(y){throw d=N(y),y}finally{t.prototype.pXt.call(this,null),d!==null&&W(d)}}}return gn.ShouldPreventDefault(u,m,l,i,r,(o&16)!==0?1:0)}HandleBeforeInput(e,n,r){let i=g(()=>o,c=>{o=h(c,o)}),o=new cn;if(s(this).Ng)return 0;let a=t.prototype.VO.call(this),l=mt.Classify(e,r,(a??null)!==null?1:0);switch(l|0){case 2:t.prototype.HandleText.call(this,n);break;case 3:case 4:(a??null)!==null&&t.DeleteAroundCaret(a,(l|0)===3?1:0);break;case 5:{let c=X.ToTimeSpan(ws()),f=Se.prototype.wU.call(this);if((f??null)!==null&&(o=h(cn.P$e(0,37,0,0,13,h(c),"Enter"),o),f.Kat(i)),!s(this).Ng){let u=Se.prototype.wU.call(this);(u??null)!==null&&(o=h(cn.P$e(1,37,0,0,13,h(c),"Enter"),o),u.Kat(i))}break}}return(l|0)!==0?1:0}static DeleteAroundCaret(e,n){let r=h(s(e).Kde()),i=e.X5e(),o=ut.ce(V.Ct(0,r.wn()-2|0),r.wn()),a=e.h2e(o),l=ut.ce(r.Yn(),V.Rt(i,r.Yn()+2|0)),c=e.h2e(l),f=mt.DeletionRange(h(r),i,n,a,c);if(!f.qe()){let u=h(f);s(e).g2e(u,"")}}HandleText(e){if(s(this).Ng)return;let n=mt.SanitizeCommit(e);if(s(n).length){let r=t.prototype.VO.call(this);(r??null)!==null?r.$5e(n):Se.prototype.wU.call(this)?.Bjt(n)}}HandleComposition(e,n,r,i){s(this).Ng||s(s(this).nV).Handle(e,n,r,i)}ApplyTextInputOptions(){let e=g(()=>n,r=>{n=h(r,n)}),n=new Oi;if(!this.Ng){let r=s(this.hh).VO();if((r??null)!==null){n=h(r.Eie(),n);let i=this.GC(),o=xn.FirstLocaleHint(n._tt()),a=xn.InputModeFor(e),l=xn.EnterKeyHintFor(e);ho(i,o,a,l)}else ho(this.GC(),null,"text",null)}}HandleFocus(e){!s(this).Ng&&(e|0)!==(this._0|0)&&(s(this)._0=!!e,this.wU()?.kZn(e))}HandleActivation(e){if(s(this).Ng||(e|0)===(this.eBe|0))return;s(this).eBe=!!e;let n=A(this.wU(),"[AwAUI.Platform]AwAUI.Platform.IWindowLifecycleEvents");n!==null&&(n.YZn(e),n.Rjt(e?1:2))}HandleLifecycle(e){if(!s(this).Ng){(e|0)>=0&&(e|0)<=4||(e=0);let n=e;(n|0)!==(s(this).gXt|0)&&(s(this).gXt=n,A(this.wU(),"[AwAUI.Platform]AwAUI.Platform.IWindowLifecycleEvents")?.Rjt(n))}}HandleFullscreen(e){if(!s(this).Ng){let n=e?3:0;n!==(s(this).tBe|0)&&(s(this).tBe=n,A(this.wU(),"[AwAUI.Platform]AwAUI.Platform.IWindowStateEvents")?.QZn(n))}}ReadSafeArea(){{let e=D(n=>{try{if((()=>{let r=A(n,"System.Exception");return r!==null&&A(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let n=Gt((r=>Array.isArray(r)?Float64Array.from(r):r)(Us(t.prototype.GC.call(this))),"System.Double[]",Js);return(n??null)!==null&&n.length>=4?Ae.q_e(U(n,0,!1),U(n,1,!1),U(n,2,!1),U(n,3,!1)):Ae.zs()}finally{C(e)}}catch(n){if(R(e,n)===0)return Ae.zs();throw n}}}RefreshSafeArea(){let e=t.prototype.ReadSafeArea.call(this);if(Ae.op_Inequality(h(e),h(s(this)._safeArea))){let r=h(e);Ir(s(this),"_safeArea",r),A(this.wU(),"[AwAUI.Platform]AwAUI.Platform.IWindowLifecycleEvents")?.OZn(h(e))}let n=t.ReadPwaTitleBarInsets();if(Ae.op_Inequality(h(n),h(s(this)._titleBarInsets))){let r=h(n);Ir(s(this),"_titleBarInsets",r),A(this.wU(),"[AwAUI.Platform]AwAUI.Platform.IWindowLifecycleEvents")?.HZn(h(n))}}static ReadPwaTitleBarInsets(){{let e=D(n=>{try{if((()=>{let r=A(n,"System.Exception");return r!==null&&A(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let n=Gt((r=>Array.isArray(r)?Float64Array.from(r):r)(Xs()),"System.Double[]",Js);return(n??null)!==null&&n.length>=5?ei.ComputePwaTitleBarInsets(1,U(n,0,!1),U(n,1,!1),U(n,2,!1),U(n,3,!1),U(n,4,!1)):Ae.zs()}finally{C(e)}}catch(n){if(R(e,n)===0)return Ae.zs();throw n}}}HandleVisibility(e){if(!s(this).Ng)switch(s(s(this).Mye).SetVisible(e)|0){case 1:Wr(t.prototype.GC.call(this));break;case 2:fo(t.prototype.GC.call(this))}}HandlePaste(e,n){let r;if(s(this).Ng)return;let i=mt.SanitizeCommit(e),o=A(Se.prototype.wU.call(this),"[AwAUI.Platform]AwAUI.Platform.IWindowClipboardEvents");if(!(o!==null&&(r=nt.Parse(n),o.VZn(i,r)))&&s(i).length&&!s(s(s(this).wg).jy()).RaisePasted(this,i)){let a=t.prototype.VO.call(this);if((a??null)!==null){let l=h(a.Kde());a.g2e(l,i)}else Se.prototype.wU.call(this)?.Bjt(i)}}HandleCopy(e){let n=new Oi;if(s(this).Ng)return null;let r=s(s(s(this).wg).jy())._Is();if((r??null)!==null)return r(this,!!e);let i=t.prototype.VO.call(this);if((i??null)===null)return null;let o=h(i.Kde());if(!o.qe()&&(n=h(i.Eie(),n),!n.oU())){let a=h(o),l=i.h2e(a);if(e){let c=h(o);i.g2e(c,"")}return l}return null}AwAUI_2EBrowser_2EITextInputSink_2EOnComposition(e){s(t.prototype.pM.call(this)).OnComposition(e)}AwAUI_2EBrowser_2EITextInputSink_2EOnCommit(e){this.HandleText(e)}Aot(e){this.ApplyTextInputOptions()}CIs(e){return this.AwAUI_2EBrowser_2EITextInputSink_2EOnCommit(e)}JOe(e){return this.AwAUI_2EBrowser_2EITextInputSink_2EOnComposition(e)}ods(){return this.rXt()}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},ii=class t extends Bi{constructor(e){super(),w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserWindow/BrowserSurface","[AwAUI.Graphics]AwAUI.Graphics.IFramebufferSurface","System.IDisposable","[AwAUI.Graphics]AwAUI.Graphics.NativeSurface","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserWindow/BrowserSurface"),Bi.prototype.le.call(this),this._owner=e}UL=null;_owner=null;TJ=null;Ht(){return s(this._owner)._metrics.cH()}Ma(){return s(this._owner)._metrics.Ma()}GetFeature(){return Y(A(this,"[AwAUI.Graphics]AwAUI.Graphics.IFramebufferSurface"),"[AwAUI.Graphics]AwAUI.Graphics.IFramebufferSurface",!1)??s(this._owner).GetFeature()}Wat(){return Y(A(this,"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareLcdTextSurface"),"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareLcdTextSurface",!1)??s(this._owner).ads()}Ads(){return Y(A(this,"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareRasterTimingSink"),"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareRasterTimingSink",!1)??s(this._owner).ids()}uds(){return Y(A(this,"[AwAUI.Graphics]AwAUI.Graphics.IWebCanvasSurface"),"[AwAUI.Graphics]AwAUI.Graphics.IWebCanvasSurface",!1)??s(this._owner).rds()}Lock(){if(s(this._owner).Ng)throw s(on("BrowserWindow"));let e=h(this.Ht());if(e.qe()&&e.le(1,1),!((this.UL??null)!==null&&!_e.op_Inequality(s(this.UL).Ht(),h(e)))){let n=this.UL;(n??null)===null||n.Dispose(),this.UL=null;let r=Fi.M3(h(e),0);this.UL=r}return new oi(this.UL,this._owner)}Unpremultiplied(e){if((this.TJ??null)===null||_e.op_Inequality(s(this.TJ).Ht(),s(e).Ht())){let r=this.TJ;(r??null)===null||r.Dispose(),this.TJ=null;let i=Fi.M3(s(e).Ht(),0);this.TJ=i}let n=Lt(s(e)._d(),e.fe());return ri.UnpremultiplyRgba(gi(e.BR(),n,1,"Uint8",Uint8Array),gi(s(this.TJ).BR(),n,1,"Uint8",Uint8Array)),this.TJ}Dispose(){let e=this.UL;(e??null)===null||e.Dispose(),this.UL=null;let n=this.TJ;(n??null)===null||n.Dispose(),this.TJ=null}xBt(){return this.Lock()}$_e(e){return xa.prototype.$_e.call(this,e)}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},oi=class t{constructor(e,n){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserWindow/BrowserSurface/Locked","[AwAUI.Graphics]AwAUI.Graphics.ILockedFramebuffer","System.IDisposable","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserWindow/BrowserSurface/Locked"),this.Bh=e,this._owner=n}Bh=null;er=!1;_owner=null;BR(){return s(this.Bh).BR()}Ht(){return s(this.Bh).Ht()}_d(){return s(this.Bh)._d()}xi(){return s(this.Bh).xi()}Dispose(){if(!this.er){this.er=!0;let e=this._owner,n=this.Bh;s(e).Present(n)}}cds(){return this.BR()}mds(){return this.xi()}dds(){return this._d()}hds(){return this.Ht()}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},Zs=(t,...e)=>t.Aot(...e),el=(t,...e)=>t.RequestFrame(...e);function xv(t,e){return G(t,e,()=>t[e],n=>{t[e]=n})}b(new URL("./AwAUI/Browser/BrowserWindow.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserWindow",Jn.prototype,null,["$backing$PresentCount"],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserWindow/BrowserSurface",ii.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserWindow/BrowserSurface/Locked",oi.prototype,null,[],!1]],[["[AwAUI.Browser]AwAUI.Browser.BrowserWindow::<.ctor>b__20_0|32/0/1/void<[AwAUI.Platform]AwAUI.Platform.ITextInputClient>|","System.Action<[AwAUI.Platform]AwAUI.Platform.ITextInputClient>",Zs],["[AwAUI.Platform]AwAUI.Platform.WindowImpl::RequestFrame|32/0/0/void|","System.Action",el]],[],["../Graphics/Backends.js","../Graphics/Bitmap.js","../Pixels.js","../Platform/DragDrop.js","../Platform/GestureInput.js","../Platform/Input.js","../Platform/TextInput.js","../Platform/WindowImpl.js","../Platform/WindowLifecycle.js","../Point.js","./Accessibility/BrowserAccessibilityBridge.js","./BrowserDragCodec.js","./BrowserNativeViewHost.js","./BrowserStorageProvider.js","./BrowserTextInput.js","./BrowserWindowChromeLogic.js","./CanvasMetrics.js","./DomKeyMap.js","./DomProtocol.js","./FrameBytes.js","./FrameScheduler.js","./PointerTranslator.js","./PresentHelpers.js","./TextComposition.js","./TextInputHintsMapping.js"],null);function Js(t){return F($(Float64Array),t,"System.Double",null)}var Ct=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.AttachAlreadyAttached","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.AttachAlreadyAttached")}static ue(e,n){return n??=new t,n}$fieldsEqual(e){return!0}},Et=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.AttachNoContext","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.AttachNoContext")}static ue(e,n){return n??=new t,n}$fieldsEqual(e){return!0}},rt=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.AttachNotFound","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.AttachNotFound")}static ue(e,n){return n??=new t,n}$fieldsEqual(e){return!0}},Sn=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.AttachResult","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.AttachResult")}static ErrorAlreadyAttached=0;static ErrorNoContext=0;static Fields=0;static TagAlreadyAttached=0;static TagNoContext=0;static TagNotFound=0;static TagOk=0;Ix=new De;sn=0;static ue(e,n){return n??=new t,n.Ix=h(e.Ix,n.Ix),n.sn=e.sn,n}$fieldsEqual(e){return!(!v(this.sn,e.sn,"System.Byte")||!v(this.Ix,e.Ix,"[AwAUI.Browser]AwAUI.Browser.AttachedCanvas"))}$hashCode(){return K(this.sn,"System.Byte")}static fIs(e){let n=new t;return n.bIs(e),n}bIs(e){this.sn=3,this.Ix=h(e,this.Ix)}static qzt(e){let n=new t;return n.GIs(e),n}GIs(e){this.sn=0,h(new De,this.Ix)}static EIs(e){let n=new t;return n.TIs(e),n}TIs(e){this.sn=1,h(new De,this.Ix)}static xIs(e){let n=new t;return n.vIs(e),n}vIs(e){this.sn=2,h(new De,this.Ix)}DIs(e){return(this.sn|0)===3?(e.set(this.Ix),1):(e.set(new De),0)}BIs(e){return e.set(new rt),(this.sn|0)===0?1:0}RIs(e){return e.set(new Ct),(this.sn|0)===1?1:0}VIs(e){return e.set(new Et),(this.sn|0)===2?1:0}static Parse(e,n){let r=new rt;if((e??null)===null||!e.length)return r=new rt,t.qzt(h(r));if(e.length<7)return U(e,0,!1)!==-1?U(e,0,!1)!==-2?(r=new rt,t.qzt(h(r))):t.xIs(new Et):t.EIs(new Ct);let i=U(e,5,!1)!==1?U(e,5,!1)!==0&n:1,o=U(e,6,!1)!==0?1:0;return t.fIs(De.ce(U(e,0,!1),U(e,1,!1),U(e,2,!1),U(e,3,!1),U(e,4,!1),i,o))}},De=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.AttachedCanvas","System.IEquatable<[AwAUI.Browser]AwAUI.Browser.AttachedCanvas>","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.AttachedCanvas")}Wg=!1;s0e=0;l0e=0;a0e=0;zO=0;i0e=0;Lh=!1;static ue(e,n){return n??=new t,n.Wg=e.Wg,n.s0e=e.s0e,n.l0e=e.l0e,n.a0e=e.a0e,n.zO=e.zO,n.i0e=e.i0e,n.Lh=e.Lh,n}static ce(e,n,r,i,o,a,l){let c=new t;return c.le(e,n,r,i,o,a,l),c}le(e,n,r,i,o,a,l){this.l0e=e,this.s0e=n,this.zO=r,this.i0e=i,this.a0e=o,this.Wg=!!a,this.Lh=!!l}$zt(){return this.l0e}eXt(){return this.s0e}DWe(){return this.zO}tXt(){return this.i0e}nXt(){return this.a0e}lw(){return this.Wg}EU(){return this.Lh}Bp(){return Ne.Compute(this.$zt(),this.eXt(),this.DWe(),this.tXt(),this.nXt())}ToString(){let e=vr();return x(e,"AttachedCanvas"),x(e," { "),this.PrintMembers(e)&&H(e,32),H(e,125),Ke(e)}PrintMembers(e){x(e,"CssWidth = "),x(e,en(this.$zt(),"System.Double")),x(e,", CssHeight = "),x(e,en(this.eXt(),"System.Double")),x(e,", DevicePixelRatio = "),x(e,en(this.DWe(),"System.Double")),x(e,", DeviceWidth = "),x(e,en(this.tXt(),"System.Double")),x(e,", DeviceHeight = "),x(e,en(this.nXt(),"System.Double")),x(e,", Alpha = "),x(e,this.lw()?"True":"False"),x(e,", Visible = "),x(e,this.EU()?"True":"False"),x(e,", Metrics = ");let n=this.Bp();return x(e,n.ToString()),1}GetHashCode(){return Math.imul(Math.imul(Math.imul(Math.imul(Math.imul(Math.imul(dt(pe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.l0e,"System.Double"),-1521134295)+dt(pe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.s0e,"System.Double"),-1521134295)+dt(pe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.zO,"System.Double"),-1521134295)+dt(pe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.i0e,"System.Double"),-1521134295)+dt(pe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.a0e,"System.Double"),-1521134295)+dt(pe("System.Collections.Generic.EqualityComparer<System.Boolean>","System.Boolean"),!!this.Wg,"System.Boolean"),-1521134295)+dt(pe("System.Collections.Generic.EqualityComparer<System.Boolean>","System.Boolean"),!!this.Lh,"System.Boolean")|0}Equals(e){return A(e,"[AwAUI.Browser]AwAUI.Browser.AttachedCanvas")===null?0:this.NIs(Y(e,"[AwAUI.Browser]AwAUI.Browser.AttachedCanvas",!0))}NIs(e){let n,r,i,o,a;return He(pe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.l0e,e.l0e,"System.Double")&&He(pe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.s0e,e.s0e,"System.Double")&&He(pe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.zO,e.zO,"System.Double")&&He(pe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.i0e,e.i0e,"System.Double")&&He(pe("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.a0e,e.a0e,"System.Double")&&(a=pe("System.Collections.Generic.EqualityComparer<System.Boolean>","System.Boolean"),o=this.Wg,i=e.Wg,r=!!o,n=!!i,He(a,r,n,"System.Boolean"))?He(pe("System.Collections.Generic.EqualityComparer<System.Boolean>","System.Boolean"),!!this.Lh,!!e.Lh,"System.Boolean"):0}$hashCode(){return this.GetHashCode()}$objectEquals(e){return this.Equals(e)}$objectString(){return this.ToString()}xt(e){return this.Equals(e)}ze(){return this.GetHashCode()}};b(new URL("./AwAUI/Browser/AttachResult.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.AttachAlreadyAttached",Ct.prototype,Ct.ue,[],!1],["[AwAUI.Browser]AwAUI.Browser.AttachNoContext",Et.prototype,Et.ue,[],!1],["[AwAUI.Browser]AwAUI.Browser.AttachNotFound",rt.prototype,rt.ue,[],!1],["[AwAUI.Browser]AwAUI.Browser.AttachResult",Sn.prototype,Sn.ue,[],!1],["[AwAUI.Browser]AwAUI.Browser.AttachedCanvas",De.prototype,De.ue,[],!1]],[],[],["./CanvasMetrics.js"],null);var ai=class{static IsAllowed(e){return(e??null)===null||!Nn(e)?0:pn(e)!=="http"&&pn(e)!=="https"?ke(pn(e),"mailto",5):1}};var Zn=class t extends Ei{constructor(){super(),w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserLauncher","[AwAUI.Platform]AwAUI.Platform.Launcher","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserLauncher"),Ei.prototype.le.call(this)}CanLaunchUri(e){return ai.IsAllowed(e)}Y1e(e){if(!this.CanLaunchUri(e))return Jt(Zt(!1),"System.Threading.Tasks.Task<System.Boolean>");{let n=D(r=>{try{if((()=>{let i=A(r,"System.Exception");return i!==null&&A(i,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{return Jt(Zt(!!Vs(_r(e))),"System.Threading.Tasks.Task<System.Boolean>")}finally{C(n)}}catch(r){if(R(n,r)===0)return Jt(Zt(!1),"System.Threading.Tasks.Task<System.Boolean>");throw r}}}};b(new URL("./AwAUI/Browser/BrowserLauncher.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserLauncher",Zn.prototype,null,[],!1]],[],[],["../Platform/Launcher.js","./BrowserUriPolicy.js"],null);var er=class{le(){}};var tr=class t extends er{constructor(){super(),w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserLocationHistoryService","[AwAUI.Platform]AwAUI.Platform.LocationHistoryService","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserLocationHistoryService"),er.prototype.le.call(this)}LocationChanged=null;rA=!1;EnsureInitialized(){this.rA||(this.rA=!0,Ys())}HandleExternalLocationChanged(e){let n=this.LocationChanged;(n??null)!==null&&n(e||"/")}};b(new URL("./AwAUI/Browser/BrowserLocationHistoryService.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserLocationHistoryService",tr.prototype,null,[],!1]],[],[],["../Platform/LocationHistoryService.js"],null);var nr=class t extends Ui{constructor(){super(),w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserNotificationService","[AwAUI.Platform]AwAUI.Platform.NotificationService","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserNotificationService"),this.BAt=Je(fe("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, System.String>","System.Collections.Generic.KeyValuePair<System.String, System.String>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),Ui.prototype.le.call(this)}tAt=0;BAt=null;HandleActivated(e){let n;de(this.BAt,e,g(()=>n,r=>{n=r}),null,"System.String"),this.OnActivated(new ga(e,null,n))}HandleClosed(e){sn(this.BAt,e,"System.String"),this.OnDismissed(new ba(e,1))}};b(new URL("./AwAUI/Browser/BrowserNotifications.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserNotificationService",nr.prototype,null,[],!1]],[],[],["../Platform/Notifications.js"],null);var rr=class{Changed=null;Zh(){return h(null)}$ee(){return 0}ant(){return at.nu(500n)}AWe(){return 4}kkn(){return 16}Dje(){return 2}vjt(){return 2}dPe(){return 1}add_Changed(e){let n,r=this.Changed;do{n=r;let i=ye(Tt(n,e),"System.Action");r=Fe(z(this,"Changed",tl),i,n)}while(r!==n)}remove_Changed(e){let n,r=this.Changed;do{n=r;let i=ye(Pt(n,e),"System.Action");r=Fe(z(this,"Changed",tl),i,n)}while(r!==n)}OnChanged(){(0,this.Changed)?.()}le(){}};function tl(t,e){return G(t,e,()=>t[e],n=>{t[e]=n})}var Ut=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettingsSnapshot","System.IEquatable<[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettingsSnapshot>","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.BrowserPlatformSettingsSnapshot")}$backing$AccentColor=null;KOe=!1;qOe=!1;$Oe=!1;static ue(e,n){return n??=new t,n.$backing$AccentColor=h(e.$backing$AccentColor,n.$backing$AccentColor),n.KOe=e.KOe,n.qOe=e.qOe,n.$Oe=e.$Oe,n}static ce(e,n,r,i){let o=new t;return o.le(e,n,r,i),o}le(e,n,r,i){this.qOe=!!e,this.$backing$AccentColor=h(n,this.$backing$AccentColor),this.$Oe=!!r,this.KOe=!!i}$ee(){return this.qOe}Zh(){return h(this.$backing$AccentColor)}eHe(){return this.$Oe}tHe(){return this.KOe}FIs(e){return(this.$ee()|0)===(e.$ee()|0)&&ur(h(this.Zh()),h(e.Zh()),"[AwAUI.Foundation]AwAUI.Color")&&(this.eHe()|0)===(e.eHe()|0)&&(this.tHe()|0)===(e.tHe()|0)?1:0}Equals(e){let n=new t,r=A(e,"[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettingsSnapshot");return r!==null&&(n=Y(r,"[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettingsSnapshot",!0),1)?this.FIs(h(n)):0}GetHashCode(){return It.yIs(this.$ee()?1:0,K(h(this.Zh()),"[AwAUI.Foundation]AwAUI.Color"))}$hashCode(){return this.GetHashCode()}$objectEquals(e){return this.Equals(e)}xt(e){return this.Equals(e)}ze(){return this.GetHashCode()}},In=class t{static ParsePreferenceFlags(e){return(e??null)===null||e.length<2?F(null,2,"System.Boolean",null):F(null,2,"System.Boolean",[U(e,0,!1)!==0,U(e,1,!1)!==0])}static ParseSettings(e){let n=new Xe;if(!e)return new Ut;let r=Ge(e,124,0),i=s(r).length?U(r,0,!1)==="1":0,o=null;s(r).length>=3&&U(r,1,!1)==="1"&&t.TryParseCssColor(U(r,2,!1),g(()=>n,c=>{n=h(c,n)}))&&(o=h(h(n)));let a=s(r).length>3?U(r,3,!1)==="1":0,l=s(r).length>4?U(r,4,!1)==="1":0;return Ut.ce(i,h(o),a,l)}static TryParseCssColor(e,n){if(n.set(new Xe),st(e))return 0;let r=wt(e);return s(r).length?r.charCodeAt(0)===35?Xe.Bln(r,n):t.StartsWithFunction(r,"rgb")||t.StartsWithFunction(r,"rgba")?t.TryParseRgb(r,n):t.StartsWithFunction(r,"color")?t.TryParseColorSrgb(r,n):0:0}static StartsWithFunction(e,n){return s(e).length>s(n).length&&br(e,n,5)&&(Pe(e,n.length)|0)===40?1:0}static TryParseRgb(e,n){let r,i,o;n.set(new Xe);let a=nn(e,40),l=xi(e,41);if((a|0)<0||(l|0)<=(a|0))return 0;let c=Si(la(Te(e,a+1|0,l-a-1|0),47,32),F($(Uint16Array),3,"System.Char",[44,32,9]),1);return s(c).length<3||!t.TryParseByte(U(c,0,!1),255,g(()=>r,f=>{r=f|0}))||!t.TryParseByte(U(c,1,!1),255,g(()=>i,f=>{i=f|0}))||!t.TryParseByte(U(c,2,!1),255,g(()=>o,f=>{o=f|0}))?0:(n.set(Xe.FromRgb(r,i,o)),1)}static TryParseColorSrgb(e,n){let r,i,o;n.set(new Xe);let a=nn(e,40),l=xi(e,41);if((a|0)<0||(l|0)<=(a|0))return 0;let c=wt(Te(e,a+1|0,l-a-1|0)),f=nn(c,32);if((f|0)<0||!aa(Te(c,0,f),"srgb",5))return 0;let u=Si(rn(c,f+1|0),F($(Uint16Array),2,"System.Char",[32,9]),1);return s(u).length<3||!t.TryParseUnit(U(u,0,!1),g(()=>r,m=>{r=globalThis.Math.fround(m)}))||!t.TryParseUnit(U(u,1,!1),g(()=>i,m=>{i=globalThis.Math.fround(m)}))||!t.TryParseUnit(U(u,2,!1),g(()=>o,m=>{o=globalThis.Math.fround(m)}))?0:(n.set(Xe.ce(r,i,o,1)),1)}static TryParseByte(e,n,r){let i,o,a;if(r.set(0),e=wt(e),tn(e,"%",4)){if(!Ft(Te(e,0,s(e).length-1),167,oe("System.Globalization.CultureInfo|System.IFormatProvider"),g(()=>o,l=>{o=l})))return 0;i=o*n/100}else if(!Ft(e,167,oe("System.Globalization.CultureInfo|System.IFormatProvider"),g(()=>i,l=>{i=l})))return 0;return Number.isNaN(i)||(a=i,globalThis.Math.abs(a)===1/0)?0:(r.set(globalThis.Math.min(globalThis.Math.max(V.cI(V.$t(0,V.Ks(n,i))),0),255)|0),1)}static TryParseUnit(e,n){let r,i,o;return n.set(globalThis.Math.fround(0)),tn(e,"%",4)?Ft(Te(e,0,s(e).length-1),167,oe("System.Globalization.CultureInfo|System.IFormatProvider"),g(()=>i,a=>{i=a}))?(n.set(globalThis.Math.fround(V.$t(0,V.Ks(100,i))/100)),1):0:!Ft(e,167,oe("System.Globalization.CultureInfo|System.IFormatProvider"),g(()=>r,a=>{r=a}))||Number.isNaN(r)||(o=r,globalThis.Math.abs(o)===1/0)?0:(n.set(globalThis.Math.fround(V.$t(0,V.Ks(1,r)))),1)}};b(new URL("./AwAUI/Browser/BrowserPreferenceCodec.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettingsSnapshot",Ut.prototype,Ut.ue,[],!1]],[],[],["../Color.js","../HashCodeCompat.js"],null);var ir=class t extends rr{constructor(){super(),w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettings","[AwAUI.Platform]AwAUI.Platform.PlatformSettings","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserPlatformSettings",["_accentColor"]),rr.prototype.le.call(this)}_accentColor=null;RAt=!1;VAt=!1;rA=!1;NAt=!1;$ee(){return this.VAt}Zh(){return h(this._accentColor)}Dje(){return this.NAt?1:2}vjt(){return this.RAt?1:2}Initialize(){if(!this.rA){this.rA=!0;{let e=D(n=>{try{if((()=>{let r=A(n,"System.Exception");return r!==null&&A(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{this.Apply(In.ParseSettings(Bs()))}finally{C(e)}}catch(n){if(R(e,n)===0)this.Apply(new Ut);else throw n}}}}Refresh(){if(this.rA){let e=D(n=>{try{if((()=>{let r=A(n,"System.Exception");return r!==null&&A(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{this.Apply(In.ParseSettings(_s()))}finally{C(e)}}catch(n){if(R(e,n)!==0)throw n}}}Apply(e){let n=(e.$ee()|0)!==(this.VAt|0)||!ur(h(e.Zh()),h(this._accentColor),"[AwAUI.Foundation]AwAUI.Color")||(e.eHe()|0)!==(this.NAt|0)||(e.tHe()|0)!==(this.RAt|0)?1:0,r=e.$ee();this.VAt=!!r;let i=h(e.Zh());this._accentColor=h(i,this._accentColor);let o=e.eHe();this.NAt=!!o;let a=e.tHe();this.RAt=!!a,n&&this.OnChanged()}},or=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserPreferences","[AwAUI.Platform]AwAUI.Platform.IAppearancePreference","[AwAUI.Platform]AwAUI.Platform.IReducedMotionPreference","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserPreferences")}PrefersDarkChanged=null;PrefersReducedMotionChanged=null;rA=!1;JDe=!1;KDe=!1;MIs(){return this.JDe}HF(){return this.KDe}add_PrefersDarkChanged(e){let n,r=this.PrefersDarkChanged;do{n=r;let i=ye(Tt(n,e),"System.Action<System.Boolean>");r=Fe(z(this,"PrefersDarkChanged",si),i,n)}while(r!==n)}remove_PrefersDarkChanged(e){let n,r=this.PrefersDarkChanged;do{n=r;let i=ye(Pt(n,e),"System.Action<System.Boolean>");r=Fe(z(this,"PrefersDarkChanged",si),i,n)}while(r!==n)}add_PrefersReducedMotionChanged(e){let n,r=this.PrefersReducedMotionChanged;do{n=r;let i=ye(Tt(n,e),"System.Action<System.Boolean>");r=Fe(z(this,"PrefersReducedMotionChanged",si),i,n)}while(r!==n)}remove_PrefersReducedMotionChanged(e){let n,r=this.PrefersReducedMotionChanged;do{n=r;let i=ye(Pt(n,e),"System.Action<System.Boolean>");r=Fe(z(this,"PrefersReducedMotionChanged",si),i,n)}while(r!==n)}Initialize(){if(!this.rA){this.rA=!0;{let e=D(n=>{try{if((()=>{let r=A(n,"System.Exception");return r!==null&&A(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let n=In.ParsePreferenceFlags(Gt((o=>Array.isArray(o)?Float64Array.from(o):o)(Ts()),"System.Double[]",Sv)),r=U(n,0,!1)&255;this.JDe=!!r;let i=U(n,1,!1)&255;this.KDe=!!i}finally{C(e)}}catch(n){if(R(e,n)===0)this.JDe=!1,this.KDe=!1;else throw n}}}}HandleChange(e,n){switch(e|0){case 0:if((this.JDe|0)!==(n|0)){this.JDe=!!n;let r=this.PrefersDarkChanged;(r??null)===null||r(!!n)}break;case 1:if((this.KDe|0)!==(n|0)){this.KDe=!!n;let r=this.PrefersReducedMotionChanged;(r??null)===null||r(!!n)}}}tZn(e){return this.add_PrefersDarkChanged(e)}nZn(){return this.MIs()}xZn(e){return this.remove_PrefersDarkChanged(e)}$jn(e){return this.add_PrefersReducedMotionChanged(e)}XLt(){return this.HF()}TZn(e){return this.remove_PrefersReducedMotionChanged(e)}};function si(t,e){return G(t,e,()=>t[e],n=>{t[e]=n})}b(new URL("./AwAUI/Browser/BrowserPreferences.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettings",ir.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserPreferences",or.prototype,null,[],!1]],[],[],["../Platform/PlatformSettings.js","./BrowserPreferenceCodec.js"],null);function Sv(t){return F($(Float64Array),t,"System.Double",null)}var ar=class t extends Di{constructor(){super(),w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserScreens","[AwAUI.Platform]AwAUI.Platform.Screens","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserScreens"),Di.prototype.le.call(this);{let r=D(i=>{try{if((()=>{let o=A(i,"System.Exception");return o!==null&&A(o,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{Rs()}finally{C(r)}}catch(i){if(R(r,i)!==0)throw i}}let e=t.ReadScreen(),n=F(null,1,"[AwAUI.Platform]AwAUI.Platform.Screen",[e]);this.mM=n,this.FAt=e}mM=null;FAt=null;Refresh(){let e=t.ReadScreen();if(!(s(s(this).mM).length===1&&t.Same(this.FAt,e))){let n=F(null,1,"[AwAUI.Platform]AwAUI.Platform.Screen",[e]);s(this).mM=n,this.FAt=e,this.OnChanged()}}static Same(e,n){return(s(e).Je()??null)===(s(n).Je()??null)&&Ve.op_Equality(e.Rn(),n.Rn())&&Ve.op_Equality(e.mBt(),n.mBt())&&e.h$e()===n.h$e()&&(e.g$e()|0)===(n.g$e()|0)?1:0}static ReadScreen(){let e;{let r=D(i=>{try{if((()=>{let o=A(i,"System.Exception");return o!==null&&A(o,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{e=Ds()??""}finally{C(r)}}catch(i){if(R(r,i)===0)e="";else throw i}}let n=Ge(e,124,0);if(s(n).length>=8){let r=new Float64Array(7),i=1;for(let o=0;o<r.length;o++)if(!Ft(U(n,o+1|0,!1),167,oe("System.Globalization.CultureInfo|System.IFormatProvider"),ya(r,o,!1))){i=0;break}if(i){let o=r[0],a=r[1],l=r[2],c=r[3],f=r[4],u=r[5],m=r[6];if(o>0&&a>0&&l>0&&c>0)return new Ri(U(n,0,!1)?U(n,0,!1):"Browser",Ve.Zs(0,0,Math.fround(o),Math.fround(a)),Ve.Zs(Math.fround(f),Math.fround(u),Math.fround(l),Math.fround(c)),m,1)}}return new Ri("Browser",Ve.Ra(),Ve.Ra(),1,1)}};b(new URL("./AwAUI/Browser/BrowserScreens.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserScreens",ar.prototype,null,[],!1]],[],[],["../Platform/Screens.js","../Rect.js"],null);var sr=class t{constructor(e){w(this,["[AwAUI.Browser]AwAUI.Browser.DispatchQueue","System.Object"],t.prototype,null,"AwAUI.Browser.DispatchQueue"),this._queue=Ra("System.Collections.Generic.Queue<System.Action>",null),this.OAt=e??(()=>{throw I(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"requestDrain")})()}_queue=null;OAt=null;nBe=!1;Enqueue(e){let n;if((e??null)===null)throw I(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"action");let r=this._queue;We(r);{let i=null;try{Da(this._queue,e),n=(this.nBe|0)===0?1:0,this.nBe=!0}catch(o){throw i=N(o),o}finally{ze(r),i!==null&&W(i)}}n&&s(this.OAt)()}Drain(){let e,n,r,i=this._queue;We(i);{let o=null;try{e=Er(this._queue),this.nBe=!1}catch(a){throw o=N(a),a}finally{ze(i),o!==null&&W(o)}}{let o=null;try{for(let a=0;a<(e|0);a++){let l=this._queue;We(l);{let c=null;try{if(!Er(this._queue))break;n=Ta(this._queue)}catch(f){throw c=N(f),f}finally{ze(l),c!==null&&W(c)}}s(n)()}}catch(a){throw o=N(a),a}finally{{let a=this._queue;We(a);{let l=null;try{r=(Er(this._queue)|0)>0&&(this.nBe|0)===0?1:0,r&&(this.nBe=!0)}catch(c){throw l=N(c),c}finally{ze(a),l!==null&&W(l)}}r&&s(this.OAt)()}o!==null&&W(o)}}}};b(new URL("./AwAUI/Browser/DispatchQueue.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.DispatchQueue",sr.prototype,null,[],!1]],[],[],[],null);var li=class t{constructor(){w(this,["[AwAUI.Browser]<PrivateImplementationDetails>","System.Object"],t.prototype,null,"<PrivateImplementationDetails>")}static ThrowSwitchExpressionException(e){throw s(ma(e))}},ci=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher","[AwAUI.Foundation]AwAUI.Threading.IDispatcher","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserDispatcher"),this.j2e=pi()|0,this.HAt=Do(),this._queue=new sr(Kt(this,nl,"[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher::RequestDrain|32/0/0/void|","System.Action",1,0))}HAt=null;_queue=null;j2e=0;CheckAccess(){return(pi()|0)===(this.j2e|0)?1:0}Post(e){s(this._queue).Enqueue(e)}Drain(){s(this._queue).Drain()}RequestDrain(){if(this.CheckAccess())uo();else if((this.HAt??null)!==null){let e=this.HAt,n=lr.bse??=Kt(lr.re,rl,"[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher/<>c::<RequestDrain>b__7_0|32/0/1/void<object>|","System.Threading.SendOrPostCallback",2,1,null,!0);typeof s(e).SAe=="function"?e.SAe(n,null):Ro(e,n,null)}}xn(){return this.CheckAccess()}Ol(e){return this.Post(e)}},lr=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher/<>c","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserDispatcher/<>c")}static bse=null;static re=null;static{t.re=new t}gds(e){uo()}},Dt=class t extends Ci{constructor(){super(),w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserPlatform","[AwAUI.Platform]AwAUI.Platform.PlatformBackend","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserPlatform"),this.Oe=new ci,this.aHe=an("System.Collections.Generic.Dictionary<System.Int32, [AwAUI.Browser]AwAUI.Browser.BrowserWindow>","System.Collections.Generic.KeyValuePair<System.Int32, [AwAUI.Browser]AwAUI.Browser.BrowserWindow>"),this.GN=$o(64,"System.Threading.Tasks.TaskCompletionSource<System.Boolean>","System.Boolean"),this.wXt=new Xn,this.QAt=1,Ci.prototype.le.call(this)}static s_current=null;wXt=null;sUs=null;Oe=null;GN=null;SXt=null;zAt=null;QAt=0;V$=null;JAt=null;KAt=null;PT=null;lUs=null;sN=null;aHe=null;static get_Current(){return t.s_current}static CreateAsync(e){return Ee((function*(){if((t.s_current??null)!==null)throw I(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"Only one BrowserPlatform may be created per runtime.",null,null);let n=new t;t.s_current=n;{let r=D(i=>0);try{try{let i=J(ie(co(),1));if(!ee(i)){let o=i;C(r);try{yield o}finally{Oe(r,r)}}return Z(i),n}finally{C(r)}}catch(i){throw R(r,i)===0&&(t.s_current=null),i}}})(),"System.Threading.Tasks.Task<[AwAUI.Browser]AwAUI.Browser.BrowserPlatform>")}Kl(){return this.Oe}AttachCanvas(e,n){let r=new De,i=new De,o=new rt,a=new Ct,l=new Et;if((e??null)===null)throw I(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"canvasId");Sa.VerifyAccess(this.Oe),(n??null)===null&&(n=new fi);let c=this.QAt;this.QAt=c+1|0;let f=s(n).pds()|(s(n).yds()?2:0)|(s(n).wds()?4:0)|(s(n).yXt()?8:0),u=s(n).uW(),m=Sn.Parse(Gt((y=>Array.isArray(y)?Float64Array.from(y):y)(gs(c,e,!!u,f)),"System.Double[]",Iv),s(n).uW());if(m.DIs(g(()=>i,y=>{i=h(y,i)})))r=h(i);else{if(m.BIs(g(()=>o,y=>{o=h(y,o)}))){let y="No <canvas> element with id '"+(e??"")+"'.";throw I(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],y??"Value does not fall within the expected range.",null,"canvasId")}if(m.RIs(g(()=>a,y=>{a=h(y,a)}))){let y="The <canvas> '"+(e??"")+"' is already attached to a window.";throw I(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],y??"Operation is not valid due to the current state of the object.",null,null)}if(m.VIs(g(()=>l,y=>{l=h(y,l)}))){let y="Cannot get a 2D context for <canvas> '"+(e??"")+"' (it already has another context type).";throw I(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],y??"Operation is not valid due to the current state of the object.",null,null)}li.ThrowSwitchExpressionException(ct("[AwAUI.Browser]AwAUI.Browser.AttachResult",m,!0))}let p=h(r),d=new Jn(this,c,e,n,g(()=>p,y=>{p=h(y,p)}));return lt(this.aHe,c,d,"System.Int32"),d}Exit(){Qo(this.GN,!0)}qAt(){return this.$At()}$At(){let e=s(this).V$;if((e??null)===null){let n=new nr;s(this).V$=n,e=n}return e}Sds(){if((s(this).zAt??null)===null){let e=new tr;e.EnsureInitialized(),s(this).zAt=e}return s(this).zAt}GetService(){let e=A(this,"[AwAUI.Platform]AwAUI.Platform.Launcher");if(e!==null)return e;let n=Y(A(t.prototype.jy.call(this),"[AwAUI.Platform]AwAUI.Platform.Launcher"),"[AwAUI.Platform]AwAUI.Platform.Launcher",!1)??Y(A(this.eut(),"[AwAUI.Platform]AwAUI.Platform.Launcher"),"[AwAUI.Platform]AwAUI.Platform.Launcher",!1)??Y(A(this.Tae(),"[AwAUI.Platform]AwAUI.Platform.Launcher"),"[AwAUI.Platform]AwAUI.Platform.Launcher",!1)??Y(A(this.ek(),"[AwAUI.Platform]AwAUI.Platform.Launcher"),"[AwAUI.Platform]AwAUI.Platform.Launcher",!1)??Y(A(this.qAt(),"[AwAUI.Platform]AwAUI.Platform.Launcher"),"[AwAUI.Platform]AwAUI.Platform.Launcher",!1);return(n??null)!==null?n:null}Cds(){let e=A(this,"[AwAUI.Platform]AwAUI.Platform.PlatformSettings");return e!==null?e:Y(A(t.prototype.jy.call(this),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)??Y(A(this.eut(),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)??Y(A(this.Tae(),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)??Y(A(this.ek(),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)??Y(A(this.qAt(),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)??Y(A(this.CXt(),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)}DGn(){let e=A(this,"[AwAUI.Platform]AwAUI.Platform.StorageProvider");if(e!==null)return e;let n=Y(A(t.prototype.jy.call(this),"[AwAUI.Platform]AwAUI.Platform.StorageProvider"),"[AwAUI.Platform]AwAUI.Platform.StorageProvider",!1)??Y(A(this.eut(),"[AwAUI.Platform]AwAUI.Platform.StorageProvider"),"[AwAUI.Platform]AwAUI.Platform.StorageProvider",!1)??Y(A(this.Tae(),"[AwAUI.Platform]AwAUI.Platform.StorageProvider"),"[AwAUI.Platform]AwAUI.Platform.StorageProvider",!1)??Y(A(this.ek(),"[AwAUI.Platform]AwAUI.Platform.StorageProvider"),"[AwAUI.Platform]AwAUI.Platform.StorageProvider",!1)??Y(A(this.qAt(),"[AwAUI.Platform]AwAUI.Platform.StorageProvider"),"[AwAUI.Platform]AwAUI.Platform.StorageProvider",!1);return(n??null)!==null?n:null}ZAt(){if((s(this).JAt??null)===null){let e=new or;e.Initialize(),s(this).JAt=e}return s(this).JAt}CXt(){if((s(this).PT??null)===null){let e=new ir;e.Initialize(),s(this).PT=e}return s(this).PT}eut(){let e=this.KAt;if((e??null)===null){let n=new ar;this.KAt=n,e=n}return e}ek(){let e=this.SXt;if((e??null)===null){let n=new Zn;this.SXt=n,e=n}return e}Tae(){let e=this.sN;if((e??null)===null){let n=new nt;this.sN=n,e=n}return e}jy(){return this.wXt}FindWindow(e){let n;return de(s(this).aHe,e,g(()=>n,r=>{n=r}),null,"System.Int32")?n:null}Remove(e){sn(this.aHe,s(e).GC(),"System.Int32")}DrainDispatcher(){s(s(this).Oe).Drain()}RefreshScreens(){s(this).KAt?.Refresh()}},ui=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserPlatform/<CreateAsync>d__18","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],t.prototype,t.ue,"AwAUI.Browser.BrowserPlatform/<CreateAsync>d__18")}Cs=null;$builder=null;bb=null;Wt=0;static ue(e,n){return n??=new t,n.Cs=e.Cs,n.$builder=e.$builder,n.bb=e.bb,n.Wt=e.Wt,n}$fieldsEqual(e){return!(!v(this.Wt,e.Wt,"System.Int32")||!v(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncTaskMethodBuilder<[AwAUI.Browser]AwAUI.Browser.BrowserPlatform>")||!v(this.bb,e.bb,"[AwAUI.Browser]AwAUI.Browser.BrowserPlatform")||!v(this.Cs,e.Cs,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter"))}$hashCode(){return K(this.Wt,"System.Int32")}MoveNext(){let e,n,r=this.Wt;{let i=D(o=>1);try{try{if(r){if((Dt.s_current??null)!==null)throw I(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"Only one BrowserPlatform may be created per runtime.",null,null);this.bb=new Dt,Dt.s_current=this.bb}{let o=D(a=>0);try{try{if(r){if(n=J(ie(co(),1)),!ee(n)){this.Wt=0,this.Cs=n,we(z(G(this,null,()=>this,a=>{h(a,this)}),"$builder",a=>G(a,"$builder",()=>a.get().$builder,l=>{a.get().$builder=l}),!0),g(()=>n,a=>{n=a}),this,a=>a.MoveNext());return}}else n=this.Cs,this.Cs=null,this.Wt=-1;Z(n)}finally{C(o)}}catch(a){throw R(o,a)===0&&(Dt.s_current=null),a}}e=this.bb}finally{C(i)}}catch(o){if(R(i,o)===1){let l=o;this.Wt=-2,this.bb=null,Ce(this.$builder,l);return}else throw o}}this.Wt=-2,this.bb=null,$e(this.$builder,e)}},fi=class t{constructor(){w(this,["[AwAUI.Browser]AwAUI.Browser.BrowserWindowOptions","System.Object"],t.prototype,null,"AwAUI.Browser.BrowserWindowOptions"),this.UXt=!0,this.fXt=!0,this.bXt=!0,this.Uds=!0}fds=!1;bXt=!1;UXt=!1;Uds=!1;bds=!1;fXt=!1;GXt=!1;uW(){return this.bds}pds(){return this.UXt}yds(){return this.fXt}wds(){return this.bXt}lds(){return this.fds}yXt(){return this.GXt}EXt(e){this.GXt=!!e}},nl=(t,...e)=>t.RequestDrain(...e),rl=(t,...e)=>t.gds(...e);b(new URL("./AwAUI/Browser/BrowserPlatform.js",import.meta.url).href,[["[AwAUI.Browser]<PrivateImplementationDetails>",li.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher",ci.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher/<>c",lr.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserPlatform",Dt.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserPlatform/<CreateAsync>d__18",ui.prototype,ui.ue,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserWindowOptions",fi.prototype,null,[],!1]],[["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher::RequestDrain|32/0/0/void|","System.Action",nl],["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher/<>c::<RequestDrain>b__7_0|32/0/1/void<object>|","System.Threading.SendOrPostCallback",rl]],[["[AwAUI.Browser]AwAUI.Browser.BrowserPlatform",Dt,[["s_current","s_current",!1]]]],["../Platform/PlatformBackend.js","../Threading/IDispatcher.js","./AttachResult.js","./BrowserLauncher.js","./BrowserLocationHistoryService.js","./BrowserNotifications.js","./BrowserPreferences.js","./BrowserScreens.js","./BrowserStorageProvider.js","./BrowserTextInput.js","./BrowserWindow.js","./DispatchQueue.js"],null);function Iv(t){return F($(Float64Array),t,"System.Double",null)}export{So as a,_g as b,_r as c,Bg as d,Nn as e,Lg as f,pn as g,Qa as h,Pl as i,_l as j,Bl as k,Ll as l,Fl as m,Za as n,Gl as o,kl as p,Ol as q,Ml as r,ql as s,Nl as t,Wl as u,zl as v,jl as w,Hl as x,Vl as y,Yl as z,Kl as A,Xl as B,$l as C,Ql as D,Jl as E,Zl as F,ec as G,tc as H,nc as I,rc as J,ic as K,oc as L,ac as M,sc as N,lc as O,cc as P,uc as Q,fc as R,mc as S,pc as T,hc as U,dc as V,yc as W,Ac as X,vc as Y,wc as Z,gc as _,bc as $,xc as aa,Sc as ba,Ic as ca,Cc as da,Ec as ea,Uc as fa,Dc as ga,Rc as ha,Tc as ia,Pc as ja,_c as ka,Bc as la,Lc as ma,Fc as na,Gc as oa,kc as pa,Oc as qa,Mc as ra,qc as sa,Nc as ta,Wc as ua,zc as va,jc as wa,Hc as xa,Vc as ya,Yc as za,Kc as Aa,Xc as Ba,$c as Ca,Qc as Da,Jc as Ea,Zc as Fa,eu as Ga,tu as Ha,nu as Ia,ru as Ja,iu as Ka,ou as La,au as Ma,su as Na,lu as Oa,cu as Pa,uu as Qa,fu as Ra,mu as Sa,pu as Ta,hu as Ua,du as Va,yu as Wa,Au as Xa,vu as Ya,wu as Za,gu as _a,bu as $a,xu as ab,Su as bb,Iu as cb,Cu as db,Eu as eb,Uu as fb,Du as gb,Ru as hb,Tu as ib,Pu as jb,_u as kb,Bu as lb,Lu as mb,Fu as nb,Gu as ob,ku as pb,Ou as qb,Mu as rb,qu as sb,Nu as tb,Wu as ub,zu as vb,ju as wb,Hu as xb,Vu as yb,Yu as zb,Ku as Ab,Xu as Bb,$u as Cb,Qu as Db,Ju as Eb,Zu as Fb,ef as Gb,tf as Hb,nf as Ib,rf as Jb,of as Kb,af as Lb,sf as Mb,lf as Nb,cf as Ob,uf as Pb,ff as Qb,mf as Rb,pf as Sb,hf as Tb,df as Ub,yf as Vb,Af as Wb,vf as Xb,wf as Yb,gf as Zb,bf as _b,xf as $b,Sf as ac,If as bc,Cf as cc,Ef as dc,Uf as ec,Df as fc,Rf as gc,Tf as hc,Pf as ic,_f as jc,Bf as kc,Lf as lc,Ff as mc,Gf as nc,kf as oc,Of as pc,Mf as qc,qf as rc,Nf as sc,Wf as tc,zf as uc,jf as vc,Hf as wc,Vf as xc,Yf as yc,Kf as zc,Xf as Ac,$f as Bc,Qf as Cc,Jf as Dc,Zf as Ec,em as Fc,tm as Gc,nm as Hc,rm as Ic,im as Jc,om as Kc,am as Lc,sm as Mc,lm as Nc,cm as Oc,um as Pc,fm as Qc,mm as Rc,pm as Sc,hm as Tc,dm as Uc,ym as Vc,Am as Wc,vm as Xc,wm as Yc,gm as Zc,bm as _c,xm as $c,Sm as ad,Im as bd,Cm as cd,Em as dd,Um as ed,Dm as fd,Rm as gd,Tm as hd,Pm as id,_m as jd,Bm as kd,Lm as ld,Fm as md,Gm as nd,km as od,Om as pd,Mm as qd,qm as rd,Nm as sd,Wm as td,zm as ud,jm as vd,Hm as wd,Vm as xd,Ym as yd,Km as zd,Xm as Ad,$m as Bd,Qm as Cd,Jm as Dd,Zm as Ed,ep as Fd,tp as Gd,np as Hd,rp as Id,ip as Jd,op as Kd,ap as Ld,sp as Md,lp as Nd,cp as Od,up as Pd,fp as Qd,mp as Rd,pp as Sd,hp as Td,dp as Ud,yp as Vd,Ap as Wd,vp as Xd,wp as Yd,gp as Zd,bp as _d,xp as $d,Sp as ae,Ip as be,Cp as ce,Ep as de,Up as ee,Dp as fe,Rp as ge,Tp as he,Pp as ie,_p as je,Bp as ke,Lp as le,Fp as me,Gp as ne,kp as oe,Op as pe,Mp as qe,qp as re,Np as se,Wp as te,zp as ue,jp as ve,Hp as we,Vp as xe,Yp as ye,Kp as ze,Xp as Ae,$p as Be,Qp as Ce,Jp as De,Zp as Ee,eh as Fe,th as Ge,nh as He,rh as Ie,ih as Je,oh as Ke,ah as Le,sh as Me,lh as Ne,ch as Oe,uh as Pe,fh as Qe,mh as Re,ph as Se,hh as Te,dh as Ue,yh as Ve,Ah as We,vh as Xe,wh as Ye,gh as Ze,bh as _e,xh as $e,Sh as af,Ih as bf,Ch as cf,Eh as df,Uh as ef,Dh as ff,Rh as gf,Th as hf,Ph as if,_h as jf,Bh as kf,Lh as lf,Fh as mf,Gh as nf,kh as of,Oh as pf,Mh as qf,qh as rf,Nh as sf,Wh as tf,zh as uf,jh as vf,Hh as wf,Vh as xf,Yh as yf,Kh as zf,Xh as Af,$h as Bf,Qh as Cf,Jh as Df,Zh as Ef,ed as Ff,td as Gf,nd as Hf,rd as If,id as Jf,od as Kf,ad as Lf,sd as Mf,ld as Nf,cd as Of,ud as Pf,fd as Qf,md as Rf,pd as Sf,hd as Tf,dd as Uf,yd as Vf,Ad as Wf,vd as Xf,wd as Yf,gd as Zf,bd as _f,xd as $f,Sd as ag,Id as bg,Cd as cg,Ed as dg,Ud as eg,Dd as fg,Rd as gg,Td as hg,Pd as ig,_d as jg,Bd as kg,Ld as lg,Fd as mg,Gd as ng,kd as og,Od as pg,Md as qg,qd as rg,Nd as sg,Wd as tg,zd as ug,jd as vg,Hd as wg,Vd as xg,Yd as yg,Kd as zg,Xd as Ag,$d as Bg,Qd as Cg,Jd as Dg,Zd as Eg,e0 as Fg,t0 as Gg,n0 as Hg,r0 as Ig,i0 as Jg,o0 as Kg,a0 as Lg,s0 as Mg,l0 as Ng,c0 as Og,u0 as Pg,f0 as Qg,m0 as Rg,p0 as Sg,h0 as Tg,d0 as Ug,y0 as Vg,A0 as Wg,v0 as Xg,w0 as Yg,g0 as Zg,b0 as _g,x0 as $g,S0 as ah,I0 as bh,C0 as ch,E0 as dh,U0 as eh,D0 as fh,R0 as gh,T0 as hh,P0 as ih,_0 as jh,B0 as kh,L0 as lh,F0 as mh,G0 as nh,k0 as oh,O0 as ph,M0 as qh,q0 as rh,N0 as sh,W0 as th,z0 as uh,j0 as vh,H0 as wh,V0 as xh,Y0 as yh,K0 as zh,X0 as Ah,$0 as Bh,Q0 as Ch,J0 as Dh,Z0 as Eh,ey as Fh,ty as Gh,ny as Hh,ry as Ih,iy as Jh,oy as Kh,ay as Lh,sy as Mh,ly as Nh,cy as Oh,uy as Ph,fy as Qh,my as Rh,py as Sh,hy as Th,dy as Uh,yy as Vh,Ay as Wh,vy as Xh,wy as Yh,gy as Zh,by as _h,xy as $h,Sy as ai,Iy as bi,Cy as ci,Ey as di,Uy as ei,Dy as fi,Ry as gi,Ty as hi,Py as ii,_y as ji,By as ki,Ly as li,Fy as mi,Gy as ni,ky as oi,Oy as pi,es as qi,My as ri,qy as si,Ny as ti,Wy as ui,zy as vi,jy as wi,Hy as xi,Vy as yi,Yy as zi,Ky as Ai,Xy as Bi,$y as Ci,Qy as Di,Jy as Ei,Zy as Fi,eA as Gi,tA as Hi,nA as Ii,rA as Ji,iA as Ki,oA as Li,aA as Mi,sA as Ni,lA as Oi,cA as Pi,uA as Qi,fA as Ri,mA as Si,pA as Ti,hA as Ui,dA as Vi,yA as Wi,AA as Xi,vA as Yi,wA as Zi,gA as _i,bA as $i,xA as aj,SA as bj,IA as cj,CA as dj,EA as ej,UA as fj,DA as gj,RA as hj,zr as ij,jr as jj,Hr as kj,Dt as lj,fi as mj,Dr as nj,un as oj,ft as pj,Rr as qj,jt as rj,Be as sj,zg as tj,jg as uj};
